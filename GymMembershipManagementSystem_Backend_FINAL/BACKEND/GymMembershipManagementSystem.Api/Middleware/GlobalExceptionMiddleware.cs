using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;

namespace GymMembershipManagementSystem.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var oracleEx = FindOracleException(exception);
        HttpStatusCode statusCode;
        string message;

        if (oracleEx is not null)
        {
            (statusCode, message) = MapOracleException(oracleEx);
        }
        else
        {
            statusCode = exception switch
            {
                KeyNotFoundException => HttpStatusCode.NotFound,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                InvalidOperationException => HttpStatusCode.Conflict,
                ArgumentException => HttpStatusCode.BadRequest,
                DbUpdateConcurrencyException => HttpStatusCode.Conflict,
                _ => HttpStatusCode.InternalServerError
            };

            message = statusCode == HttpStatusCode.InternalServerError
                ? "An unexpected server error occurred. Please try again."
                : exception.Message;
        }

        if (context.Response.HasStarted)
        {
            return Task.CompletedTask; // headers already sent; nothing more can be written
        }

        context.Response.Clear();
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            success = false,
            message,
            statusCode = (int)statusCode
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private static OracleException? FindOracleException(Exception ex)
    {
        var current = ex;
        while (current is not null)
        {
            if (current is OracleException oraEx)
                return oraEx;
            current = current.InnerException;
        }
        return null;
    }

    // Error numbers raised by the PL/SQL packages (RAISE_APPLICATION_ERROR) in DATABASE/02..04 and
    // the standard Oracle constraint errors. Keep this table in sync with the package bodies.
    private static (HttpStatusCode, string) MapOracleException(OracleException ex)
    {
        return ex.Number switch
        {
            // --- PKG_BOOKING_MANAGEMENT / PKG_CLASS_MANAGEMENT / PKG_MEMBERSHIP_MANAGEMENT ---
            20001 => (HttpStatusCode.Conflict, "This fitness class has reached full capacity. Overbooking is not permitted."),
            20002 => (HttpStatusCode.BadRequest, "Invalid value supplied (booking status is not recognised or capacity is not greater than zero)."),
            20003 => (HttpStatusCode.Conflict, "Class capacity cannot be reduced below existing active bookings."),
            20004 => (HttpStatusCode.NotFound, "Fitness class was not found."),
            20010 => (HttpStatusCode.NotFound, "Membership plan was not found."),
            20011 => (HttpStatusCode.NotFound, "Membership or membership plan was not found."),
            20012 => (HttpStatusCode.NotFound, "Fitness class was not found."),
            20013 => (HttpStatusCode.NotFound, "Booking or target class was not found."),
            20014 => (HttpStatusCode.Conflict, "This fitness class is currently inactive and cannot accept bookings."),

            // --- Standard Oracle errors ---
            1 => (HttpStatusCode.Conflict, "A duplicate record violates a unique database constraint (email, phone, reference, or active booking)."),
            1400 => (HttpStatusCode.BadRequest, "A required value is missing."),
            1438 => (HttpStatusCode.BadRequest, "A numeric value exceeds the allowed precision."),
            2290 => (HttpStatusCode.BadRequest, "Input value violates a database check constraint."),
            2291 => (HttpStatusCode.BadRequest, "Referenced parent record (plan, member, trainer, or class) was not found."),
            2292 => (HttpStatusCode.Conflict, "Cannot delete record because dependent records exist."),
            12899 => (HttpStatusCode.BadRequest, "A text value is longer than the allowed maximum length."),
            _ => (HttpStatusCode.InternalServerError, "A database error occurred while processing your request.")
        };
    }
}
