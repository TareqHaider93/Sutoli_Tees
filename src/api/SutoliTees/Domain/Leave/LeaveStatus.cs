namespace SutoliTees.Domain.Leave;

/// <summary>
/// The four leave states, spelled as the module rules and GR-018 spell them. Only
/// <see cref="Approved"/> makes a person absent.
/// </summary>
public static class LeaveStatus
{
    public const string Pending = "pending";
    public const string Approved = "approved";
    public const string Refused = "refused";
    public const string Cancelled = "cancelled";

    public static readonly IReadOnlyList<string> All = [Pending, Approved, Refused, Cancelled];
}
