namespace SutoliTees.Domain.Leads;

/// <summary>
/// One row of <c>lead_owner_history</c>: the lead went to this employee at this moment. Only
/// <see cref="Lead"/> makes one, so the owner and the history cannot disagree.
/// </summary>
public sealed class OwnershipChange
{
    internal OwnershipChange(Guid ownerEmployeeId, DateTimeOffset changedAt)
    {
        OwnerEmployeeId = ownerEmployeeId;
        ChangedAt = changedAt;
    }

    // Rows are only appended, each as its change happens, so this is the order of the changes.
    public int Sequence { get; private set; }

    public Guid LeadId { get; private set; }

    // The new owner only; the previous one is the row before. From or to is GR-061.
    public Guid OwnerEmployeeId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}
