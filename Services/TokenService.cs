using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TrainingCenterManagement.API.DTOs.Auth;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models.Identity;
using TrainingCenterManagement.API.Settings;

namespace TrainingCenterManagement.API.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public AuthResponseDto CreateToken(
        ApplicationUser user,
        IList<string> roles,
        IList<Claim> userClaims)
    {
        var now = DateTime.UtcNow;

        var expiresAt = now.AddMinutes(
            _jwtSettings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new Claim("sub", user.Id),
            new Claim("jti", Guid.NewGuid().ToString()),
            new Claim("name", user.FullName)
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            claims.Add(new Claim("email", user.Email));
        }

        foreach (var role in roles)
        {
            claims.Add(new Claim("role", role));
        }

        var reservedClaimTypes = new HashSet<string>(
            StringComparer.Ordinal)
        {
            "sub",
            "jti",
            "name",
            "email",
            "role",
            "iss",
            "aud",
            "exp",
            "nbf",
            "iat"
        };

        foreach (var claim in userClaims)
        {
            if (!reservedClaimTypes.Contains(claim.Type))
            {
                claims.Add(new Claim(claim.Type, claim.Value));
            }
        }

        var keyBytes = Convert.FromBase64String(
            _jwtSettings.SecretKey);

        var securityKey = new SymmetricSecurityKey(keyBytes);

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new AuthResponseDto
        {
            AccessToken = tokenString,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,

            User = new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            }
        };
    }
}