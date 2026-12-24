namespace SutoliTees.Domain.Assignment;

/// <summary>
/// What a deadline move did: the lead left <paramref name="PreviousOwnerEmployeeId"/>, went to
/// <paramref name="NewOwnerEmployeeId"/> or waits with no owner when it is null (GR-037, GR-049).
/// </summary>
public sealed record MoveOutcome(Guid LeadId, Guid PreviousOwnerEmployeeId, Guid? NewOwnerEmployeeId);
