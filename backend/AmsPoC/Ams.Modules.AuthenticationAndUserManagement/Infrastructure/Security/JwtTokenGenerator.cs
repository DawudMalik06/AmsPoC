using System.Security.Claims;
using System.Text;
using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Ams.Modules.AuthenticationAndUserManagement.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Security;

internal sealed class JwtTokenGenerator : IJwtTokenGenerator {
    private readonly JwtOptions _options;

    public JwtTokenGenerator(IOptions<JwtOptions> options) {
        _options = options.Value;
    }

    public string Generate(User user) {
        ArgumentNullException.ThrowIfNull(user);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;

        var claims = new List<Claim> {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new("university_id", user.UniversityId),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.RoleName),
            new(ClaimTypes.Email, user.Email)
        };

        var descriptor = new SecurityTokenDescriptor {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            NotBefore = now,
            IssuedAt = now,
            Expires = now.AddMinutes(_options.ExpiryMinutes),
            SigningCredentials = credentials
        };

        var handler = new JsonWebTokenHandler();
        return handler.CreateToken(descriptor);
    }
}