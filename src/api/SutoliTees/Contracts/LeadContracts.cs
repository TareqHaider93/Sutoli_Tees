using SutoliTees.Domain.Leads;

namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>PATCH /leads/{id}/stage</c>. The reason is read only for lost; the amount is
/// required before a move to won (GR-056, ADR 0019).
/// </summary>
public sealed record MoveStageRequest(string? Stage, string? Reason, decimal? Amount);

public sealed record LeadResponse(
    Guid Id,
    Guid CustomerId,
    int Quantity,
    string Sizes,
    string Colours,
    DateOnly Deadline,
    string Stage,
    string? LostReason,
    DateTimeOffset? FirstContactedAt,
    decimal? Amount,
    DateOnly? NextFollowUpDate)
{
    public static LeadResponse From(Lead lead) => new(
        lead.Id,
        lead.CustomerId,
        lead.Quantity,
        lead.Sizes,
        lead.Colours,
        lead.Deadline,
        lead.Stage,
        lead.LostReason,
        lead.FirstContactedAt,
        lead.Amount,
        lead.NextFollowUpDate);
}
