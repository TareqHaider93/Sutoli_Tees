using System.ComponentModel.DataAnnotations;

namespace SutoliTees.Auth;

/// <summary>
/// The token settings, bound from configuration.
/// </summary>
/// <remarks>
/// Sign-in is connected (ADR 0014, ADR 0023): <see cref="JwtTokenService"/> issues the token
/// and <c>POST /auth/login</c> sets it in an HttpOnly cookie. <see cref="AccessTokenMinutes"/>
/// is the committed default; the token lifetime is still PENDING GR-010 (ADR 0023), so no ruling
/// value replaces it.
/// </remarks>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// The signing key. Read from the environment and never committed; <c>.env</c> is
    /// gitignored and <c>.env.example</c> carries only a placeholder.
    /// </summary>
    [Required]
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "sutoli-tees";

    public string Audience { get; set; } = "sutoli-tees";

    /// <summary>Short-lived by default; a longer session would be a new decision and a new ADR.</summary>
    public int AccessTokenMinutes { get; set; } = 60;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Key) || Key.Length < 32)
        {
            throw new InvalidOperationException(
                $"{SectionName}:Key must be at least 32 characters. Set it in .env; never commit it.");
        }

        if (AccessTokenMinutes is < 1 or > 1440)
        {
            throw new InvalidOperationException($"{SectionName}:AccessTokenMinutes must be between 1 and 1440.");
        }
    }
}
