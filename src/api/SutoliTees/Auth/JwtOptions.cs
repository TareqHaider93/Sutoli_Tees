using System.ComponentModel.DataAnnotations;

namespace SutoliTees.Auth;

/// <summary>
/// The token settings, bound from configuration.
/// </summary>
/// <remarks>
/// **Sign-in is set up but not connected.** See <c>docs/adr/0011-auth-deferred.md</c>. This
/// type, <see cref="JwtTokenService"/> and the Identity packages are committed so the
/// connecting commit is a wiring change; no route reads a token today and every route answers
/// without one.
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
