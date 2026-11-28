using System.Text;
using GymMembershipManagementSystem.Api.Data;
using GymMembershipManagementSystem.Api.Middleware;
using GymMembershipManagementSystem.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure Oracle Database via Entity Framework Core
var oracleConnectionString = builder.Configuration.GetConnectionString("OracleDb")
    ?? throw new InvalidOperationException("OracleDb connection string is missing in configuration.");

// Fail fast with a clear message if the owner has not replaced the placeholder values
// shipped in appsettings.json (real values belong in user-secrets, environment variables
// or a git-ignored appsettings.Development.json - see INSTALLATION_GUIDE.md).
if (oracleConnectionString.Contains("REPLACE_WITH", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "ConnectionStrings:OracleDb still contains a REPLACE_WITH_... placeholder. " +
        "Configure your Oracle service name, user and password (see INSTALLATION_GUIDE.md, section 'Configure the backend').");
}

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseOracle(oracleConnectionString));

// Register Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IFitnessClassService, FitnessClassService>();
builder.Services.AddScoped<IClassBookingService, ClassBookingService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Configure JWT Bearer Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey is missing in configuration.");

if (secretKey.Contains("REPLACE_WITH", StringComparison.OrdinalIgnoreCase) || secretKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:SecretKey must be a private random value of at least 32 characters " +
        "(placeholder values are rejected). See INSTALLATION_GUIDE.md, section 'Configure the backend'.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero, // token expires exactly at its 'exp' time (default tolerance is 5 minutes)
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization();

// Configure CORS for Angular Frontend
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClientPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Apex Athletics — Gym Membership Management API",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularClientPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
