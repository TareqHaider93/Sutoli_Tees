using SutoliTees.Domain.Leads;

namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>PATCH /leads/{id}/stage</c>. The reason is read only for lost; the amount is
/// required before a move to won (GR-056, ADR 0019).
/// </summary>
public sealed record MoveStageRequest(string? Stage, string? Reason, decimal? Amount);

/// <summary>
/// The body of <c>POST /leads</c> — the screen's <c>NewLead</c> (ADR 0025): the customer is named,
/// not identified. Read as strings so a malformed value answers 422 naming the field.
/// </summary>
public sealed record CreateLeadRequest(
    string? CustomerName,
    int? Quantity,
    string? Sizes,
    string? Colours,
    string? Deadline);

/// <summary>One row of the lead's ownership history, with the owner's name resolved (ADR 0025).</summary>
public sealed record OwnerChangeResponse(string OwnerName, DateTimeOffset ChangedAt);

/// <summary>
/// The lead item: <c>POST /leads</c> (201), <c>PATCH /leads/{id}/stage</c> (200) and
/// <c>GET /leads</c> items (ADR 0025). <c>ownerName</c> is null while the lead waits (GR-049);
/// <c>owners</c> is the history oldest first; <c>nextFollowUp</c> is yyyy-MM-dd or null.
/// <c>customerId</c>, <c>firstContactedAt</c> and <c>amount</c> stay as extra fields.
/// </summary>
public sealed record LeadResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    int Quantity,
    string Sizes,
    string Colours,
    DateOnly Deadline,
    string Stage,
    string? LostReason,
    string? OwnerName,
    DateOnly? NextFollowUp,
    IReadOnlyList<OwnerChangeResponse> Owners,
    DateTimeOffset? FirstContactedAt,
    decimal? Amount)
{
    public static LeadResponse From(Lead lead) => new(
        lead.Id,
        lead.CustomerId,
        lead.CustomerName,
        lead.Quantity,
        lead.Sizes,
        lead.Colours,
        lead.Deadline,
        lead.Stage,
        lead.LostReason,
        null,
        lead.NextFollowUpDate,
        [],
        lead.FirstContactedAt,
        lead.Amount);
}
