namespace SutoliTees.Domain.Reports;

/// <summary>
/// What a report needs to know about one lead. It is a read model, not the `leads` entity: the
/// entity carries no creation instant, no won instant and no money amount, and the two instants
/// and the amount are ruled (GR-071, GR-029, GR-056) and absent from it.
/// </summary>
/// <param name="Value">
/// GR-056: the money amount on the lead, absent until one is set and required before the lead may
/// move into `won`.
/// </param>
public sealed record LeadFact(
    Guid Id,
    Guid OwnerEmployeeId,
    string Stage,
    decimal? Value,
    DateTimeOffset CreatedAt,
    DateTimeOffset? WonAt,
    DateTimeOffset? FirstContactedAt);
