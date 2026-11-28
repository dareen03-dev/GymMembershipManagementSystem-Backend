using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymMembershipManagementSystem.Api.Data;
using GymMembershipManagementSystem.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GymMembershipManagementSystem.Api.Services;

public class AuthService : IAuthService
{
    private readonly GymDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(GymDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<AdminLoginResponse> LoginAsync(AdminLoginRequest request)
    {
        var normalized = request.Identifier.Trim().ToLowerInvariant();
        var admin = await _db.Admins.FirstOrDefaultAsync(a =>
            a.Username.ToLower() == normalized || a.Email.ToLower() == normalized);

        if (admin is null || !admin.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid administrator username/email or password.");
        }

        admin.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var jwtSection = _config.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured.");
        var issuer = jwtSection["Issuer"] ?? "ApexAthletics.Api";
        var audience = jwtSection["Audience"] ?? "ApexAthletics.Frontend";
        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var mins) ? mins : 480;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, admin.AdminId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, admin.Email),
            new Claim(ClaimTypes.Name, admin.Username),
            new Claim(ClaimTypes.Role, admin.Role)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new AdminLoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            Admin = new AdminProfileDto
            {
                AdminId = admin.AdminId,
                Username = admin.Username,
                Email = admin.Email,
                FullName = admin.FullName,
                Role = admin.Role
            }
        };
    }

    public async Task<AdminProfileDto> GetProfileAsync(int adminId)
    {
        var admin = await _db.Admins.AsNoTracking().FirstOrDefaultAsync(a => a.AdminId == adminId && a.IsActive)
            ?? throw new KeyNotFoundException("Administrator account not found.");

        return new AdminProfileDto
        {
            AdminId = admin.AdminId,
            Username = admin.Username,
            Email = admin.Email,
            FullName = admin.FullName,
            Role = admin.Role
        };
    }
}
