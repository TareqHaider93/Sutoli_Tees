using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SutoliTees.Auth;

/// <summary>
/// Issues a signed bearer token carrying the employee id and the role.
/// </summary>
/// <remarks>
/// **Not called by any route today.** Sign-in is set up but not connected — see
/// <c>docs/adr/0011-auth-deferred.md</c>. The connecting commit adds the sign-in endpoint that
/// calls this, and the pipeline calls that authenticate and authorize.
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
