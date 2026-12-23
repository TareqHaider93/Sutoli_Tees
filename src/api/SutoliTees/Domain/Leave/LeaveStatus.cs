namespace SutoliTees.Domain.Leave;

/// <summary>
/// The four leave states (ADR 0018 GR-018). Only <see cref="Approved"/> makes a person absent;
/// pending, refused and cancelled never do. No route sets refused or cancelled — the values exist
/// so those criteria are provable.
/// </summary>
public static class LeaveStatus
{
    public const string Pending = "pending";
    public const string Approved = "approved";
    public const string Refused = "refused";
    public const string Cancelled = "cancelled";

    public static readonly IReadOnlyList<string> All = [Pending, Approved, Refused, Cancelled];
}
