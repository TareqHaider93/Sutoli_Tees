using SutoliTees.Common;

namespace SutoliTees.Domain.Leads;

public sealed class Lead
{
    private readonly List<OwnershipChange> _history = [];

    private Lead(Guid customerId, int quantity, string sizes, string colours, DateOnly deadline)
    {
        CustomerId = customerId;
        Quantity = quantity;
        Sizes = sizes;
        Colours = colours;
        Deadline = deadline;
        Stage = Stages.New;
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    // The employee the lead belongs to, not the owner role.
    public Guid OwnerEmployeeId { get; private set; }

    public int Quantity { get; private set; }

    // Free text by the GR-055 ruling (2026-12-23), so only presence can be checked.
    public string Sizes { get; private set; }

    public string Colours { get; private set; }

    // A calendar date judged in Asia/Dhaka, by the GR-031 ruling (2026-12-23).
    public DateOnly Deadline { get; private set; }

    public string Stage { get; private set; }

    // Held only while the lead is lost (SRS-004).
    public string? LostReason { get; private set; }

    // The first move to contacted, never moved by a later one; requirement 4 measures from it.
    public DateTimeOffset? FirstContactedAt { get; private set; }

    public IReadOnlyList<OwnershipChange> History => _history;

    public static Lead Create(
        Guid customerId,
        Guid ownerEmployeeId,
        int? quantity,
        string? sizes,
        string? colours,
        DateOnly? deadline,
        DateTimeOffset now)
    {
        var missing = new List<ApiErrorField>();

        if (customerId == Guid.Empty)
        {
            missing.Add(Required("customerId", "A customer is required."));
        }

        if (quantity is null)
        {
            missing.Add(Required("quantity", "A quantity is required."));
        }

        if (string.IsNullOrWhiteSpace(sizes))
        {
            missing.Add(Required("sizes", "The sizes are required."));
        }

        if (string.IsNullOrWhiteSpace(colours))
        {
            missing.Add(Required("colours", "The colours are required."));
        }

        if (deadline is null)
        {
            missing.Add(Required("deadline", "A deadline is required."));
        }

        if (missing.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, missing);
        }

        var lead = new Lead(customerId, quantity!.Value, sizes!, colours!, deadline!.Value);
        lead.RecordOwner(ownerEmployeeId, now);
        return lead;
    }

    public void AssignTo(Guid ownerEmployeeId, DateTimeOffset now)
    {
        if (ownerEmployeeId != OwnerEmployeeId)
        {
            RecordOwner(ownerEmployeeId, now);
        }
    }

    public void MoveTo(string? stage, string? reason, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(stage))
        {
            throw ApiException.Unprocessable("stage", "required", "A stage is required.");
        }

        if (!Stages.All.Contains(stage, StringComparer.Ordinal))
        {
            throw ApiException.Unprocessable(
                "stage",
                "out_of_range",
                "The stage must be new, contacted, quotation, won or lost.");
        }

        var lost = stage == Stages.Lost;
        if (lost && string.IsNullOrWhiteSpace(reason))
        {
            throw ApiException.Unprocessable("reason", "required", "A lost lead needs a reason.");
        }

        Stage = stage;

        // Model ruling 2026-12-23: a reason sent with another stage is not stored, and leaving
        // lost drops the old one, so only a lost lead ever shows a reason.
        LostReason = lost ? reason : null;

        if (stage == Stages.Contacted && FirstContactedAt is null)
        {
            FirstContactedAt = now;
        }
    }

    // AC8.4: the moment is stored in UTC whatever offset it arrives in.
    private void RecordOwner(Guid ownerEmployeeId, DateTimeOffset now)
    {
        OwnerEmployeeId = ownerEmployeeId;
        _history.Add(new OwnershipChange(ownerEmployeeId, now.ToUniversalTime()));
    }

    private static ApiErrorField Required(string field, string message) => new(field, "required", message);
}
