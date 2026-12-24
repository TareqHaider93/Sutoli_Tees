namespace SutoliTees.Domain.Assignment;

/// <summary>
/// The input of <c>POST /leads</c> after the endpoint has read the deadline: the customer is named,
/// not identified, and found or created inside the assignment transaction (ADR 0025).
/// </summary>
public sealed record LeadDraft(
    string? CustomerName,
    int? Quantity,
    string? Sizes,
    string? Colours,
    DateOnly? Deadline);
