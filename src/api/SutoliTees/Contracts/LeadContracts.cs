using SutoliTees.Domain.Leads;

namespace SutoliTees.Contracts;

/// <summary>The body of <c>PATCH /leads/{id}/stage</c>. The reason is read only for lost.</summary>
public sealed record MoveStageRequest(string? Stage, string? Reason);

public sealed record LeadResponse(
    Guid Id,
    Guid CustomerId,
    int Quantity,
    string Sizes,
    string Colours,
    DateOnly Deadline,
    string Stage,
    string? LostReason,
    DateTimeOffset? FirstContactedAt)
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
        lead.FirstContactedAt);
}
