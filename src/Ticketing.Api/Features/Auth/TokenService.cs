using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Ticketing.Api.Domain;

namespace Ticketing.Api.Features.Auth;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}

public class TokenService(IConfiguration config) : ITokenService
{
    public AuthResponse CreateToken(User user)
    {
        var key =
            config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured");

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(config.GetValue<int>("Jwt:ExpiryMinutes"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials
        );

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
