using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SutoliTees.Auth;

/// <summary>
/// Issues a signed bearer token carrying the employee id and the role.
/// </summary>
/// <remarks>
/// Called by <c>POST /auth/login</c> (ADR 0014, ADR 0023); the token rides in the HttpOnly
/// cookie. The lifetime is the committed default, still PENDING GR-010.
/// </remarks>
public sealed class JwtTokenService
{
    private readonly JwtOptions _options;
    private readonly Common.IClock _clock;

    public JwtTokenService(JwtOptions options, Common.IClock clock)
    {
        _options = options;
        _clock = clock;
    }

    public (string Token, DateTimeOffset ExpiresAt) Issue(string employeeId, string role)
    {
        var issuedAt = _clock.UtcNow;
        var expiresAt = issuedAt.AddMinutes(_options.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, employeeId),
            new(TokenClaims.EmployeeId, employeeId),
            new(TokenClaims.Role, role),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: issuedAt.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
