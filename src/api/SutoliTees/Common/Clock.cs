namespace SutoliTees.Common;

/// <summary>
/// The clock every business rule reads. Nothing calls <see cref="DateTime.UtcNow"/> directly,
/// so a test can pin "now" and reproduce the brief's 21:30 Thursday → 11:30 Sunday example
/// exactly.
/// </summary>
/// <remarks>
/// instructions.md §Build item 10: store times in UTC and show them in the company's time
/// zone. ADR-0002: judge dates and deadlines in Dhaka time (UTC+6). The two are separate
/// steps and this is the seam that keeps them separate.
/// </remarks>
public interface IClock
{
    /// <summary>The current instant, in UTC.</summary>
    DateTimeOffset UtcNow { get; }
}

/// <summary>The real clock. Registered as a singleton in production.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

/// <summary>
/// The company's time zone, resolved once. ADR-0002 fixes it at Asia/Dhaka; the identifier
/// comes from configuration so a deployment can be corrected without a code change, but the
/// default is the ruled value.
/// </summary>
public sealed class CompanyTimeZone
{
    /// <summary>The ruled default — instructions.md §Every HR and CRM project item 2.</summary>
    public const string DefaultId = "Asia/Dhaka";

    public CompanyTimeZone(string? id)
    {
        Id = string.IsNullOrWhiteSpace(id) ? DefaultId : id;
        Zone = TimeZoneInfo.FindSystemTimeZoneById(Id);
    }

    public string Id { get; }

    public TimeZoneInfo Zone { get; }

    /// <summary>Converts a stored UTC instant into the company's wall clock.</summary>
    public DateTimeOffset ToCompany(DateTimeOffset utc) => TimeZoneInfo.ConvertTime(utc, Zone);

    /// <summary>
    /// The civil date in the company's zone. A date is not an instant, and comparing a stored
    /// UTC midnight against a Dhaka civil day is the off-by-one this method exists to prevent.
    /// </summary>
    public DateOnly CompanyDate(DateTimeOffset utc) => DateOnly.FromDateTime(ToCompany(utc).DateTime);
}
