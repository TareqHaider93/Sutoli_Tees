using SutoliTees.Common;

namespace SutoliTees.Domain.Leads;

public sealed class Lead
{
    private readonly List<OwnershipChange> _history = [];

    // EF Core binds a constructor parameter to a mapped property by name, so every parameter
    // here names one. The customer name has no column (it belongs to the customers table), so it
    // is not a parameter: it is assigned after construction and left empty by the materialiser.
    private Lead(Guid customerId, int quantity, string sizes, string colours, DateOnly deadline, DateTimeOffset createdAt)
    {
        CustomerId = customerId;
        Quantity = quantity;
        Sizes = sizes;
        Colours = colours;
        Deadline = deadline;
        Stage = Stages.New;
        CreatedAt = createdAt.ToUniversalTime();
        StageChangedAt = CreatedAt;
    }

    public Guid Id { get; private set; }

    // When the lead arrived; the GR-039 tie-break reads it (ADR 0017, ADR 0025).
    public DateTimeOffset CreatedAt { get; private set; }

    // When the stage last changed; GR-029 attributes the lead to this Dhaka month (ADR 0019, ADR 0025).
    public DateTimeOffset StageChangedAt { get; private set; }

    public Guid CustomerId { get; private set; }

    // The customer's name as the caller gave it, trimmed (ADR 0025). Kept transiently so a lead
    // that is only constructed (never stored, as in tests) still answers with its customer name;
    // a stored lead's response resolves the name from the customers table. It is not a column, so
    // it is not a constructor parameter and the materialiser leaves it empty.
    public string CustomerName { get; private set; } = string.Empty;

    // The employee the lead belongs to, not the owner role. Null for a waiting lead nobody eligible
    // could take (GR-049, ADR 0017).
    public Guid? OwnerEmployeeId { get; private set; }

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

    // Nullable while the lead is open; required before a move to won (GR-056, ADR 0019).
    public decimal? Amount { get; private set; }

    // A nullable calendar date, no default (GR-067, ADR 0020). No route writes it yet.
    public DateOnly? NextFollowUpDate { get; private set; }

    /// <summary>Whether the lead is still open (new, contacted or quotation — GR-035).</summary>
    public bool IsOpen => Stages.Open.Contains(Stage, StringComparer.Ordinal);

    public IReadOnlyList<OwnershipChange> History => _history;

    public static Lead Create(
        Guid customerId,
        Guid? ownerEmployeeId,
        int? quantity,
        string? sizes,
        string? colours,
        DateOnly? deadline,
        DateTimeOffset now,
        string? customerName = null)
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
        else if (quantity < 1)
        {
            // GR-046 (ADR 0017): a whole number of 1 or more, no maximum; ADR 0025 names the code.
            missing.Add(new ApiErrorField("quantity", "out_of_range", "A quantity must be 1 or more."));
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

        var lead = new Lead(customerId, quantity!.Value, sizes!, colours!, deadline!.Value, now)
        {
            CustomerName = (customerName ?? string.Empty).Trim(),
        };

        // A waiting lead nobody eligible can take has no owner and no history row until assigned.
        if (ownerEmployeeId is { } owner)
        {
            lead.RecordOwner(owner, now);
        }

        return lead;
    }

    public void AssignTo(Guid ownerEmployeeId, DateTimeOffset now)
    {
        if (ownerEmployeeId != OwnerEmployeeId)
        {
            RecordOwner(ownerEmployeeId, now);
        }
    }

    /// <summary>
    /// A lead whose owner passed its deadline and has nobody else eligible waits with no owner
    /// (ADR 0017 GR-037; GR-049). No history row is written: the history is the changes of owner.
    /// </summary>
    public void WaitForOwner()
    {
        OwnerEmployeeId = null;
    }

    /// <summary>The stored customer name when a lead is built without one (bolt 002 and 003 tests).</summary>
    public void NameCustomer(string customerName)
    {
        CustomerName = customerName.Trim();
    }

    public void MoveTo(string? stage, string? reason, decimal? amount, DateTimeOffset now)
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

        // GR-087 (ADR 0021): forward only, new -> contacted -> quotation -> won, and any open
        // stage -> lost. won and lost are terminal; a closed lead never moves again.
        if (!CanMoveTo(stage))
        {
            throw ApiException.Unprocessable(
                "stage",
                "not_allowed",
                "A lead moves forward only and a won or lost lead never moves again.");
        }

        var lost = stage == Stages.Lost;
        if (lost && string.IsNullOrWhiteSpace(reason))
        {
            throw ApiException.Unprocessable("reason", "required", "A lost lead needs a reason.");
        }

        // GR-056 (ADR 0019): the amount is required before the stage becomes won; a lost lead
        // needs none.
        if (stage == Stages.Won && amount is null && Amount is null)
        {
            throw ApiException.Unprocessable("amount", "required", "A won lead needs an amount.");
        }

        Stage = stage;
        StageChangedAt = now.ToUniversalTime();

        // The only way into lost is from an open stage, whose reason is null, and lost is
        // terminal, so there is no reason-dropping path (GR-087).
        if (lost)
        {
            LostReason = reason;
        }

        if (amount is not null)
        {
            Amount = amount;
        }

        if (stage == Stages.Contacted && FirstContactedAt is null)
        {
            FirstContactedAt = now.ToUniversalTime();
        }
    }

    private bool CanMoveTo(string stage) => Stage switch
    {
        Stages.New => stage is Stages.Contacted or Stages.Lost,
        Stages.Contacted => stage is Stages.Quotation or Stages.Lost,
        Stages.Quotation => stage is Stages.Won or Stages.Lost,
        _ => false,
    };

    // AC8.4: the moment is stored in UTC whatever offset it arrives in.
    private void RecordOwner(Guid ownerEmployeeId, DateTimeOffset now)
    {
        OwnerEmployeeId = ownerEmployeeId;
        _history.Add(new OwnershipChange(ownerEmployeeId, now.ToUniversalTime()));
    }

    private static ApiErrorField Required(string field, string message) => new(field, "required", message);
}
