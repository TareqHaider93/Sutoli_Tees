using SutoliTees.Common;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Reports;

public sealed record SalespersonCounts(Guid EmployeeId, string Name, int Won, int Open, int Lost);

public sealed record LeadContact(Guid LeadId, Guid OwnerEmployeeId, string Stage, decimal? FirstContactHours);

/// <param name="TargetAmount">Null when no target is set, so the absence is never read as a zero.</param>
public sealed record TargetView(ReportMonth Month, decimal? TargetAmount, decimal WonRevenue);

/// <summary>
/// The two reads, composed from the source and the rules. Both endpoints will call this; neither
/// is mapped yet, because the routes need files this bolt does not own.
/// </summary>
public sealed class ReportReader(IReportSource source, CompanyTimeZone company, IClock clock)
{
    public async Task<IReadOnlyList<SalespersonCounts>> CountPerSalespersonAsync(
        Caller caller,
        ReportMonth month,
        CancellationToken cancellationToken = default)
    {
        var salespeople = await source.ListSalespeopleAsync(caller, cancellationToken);
        var counts = await source.CountLeadsByOwnerAndStageAsync(caller, month, cancellationToken);

        // Every salesperson is walked, so one with no rows in the counts still appears. An inner
        // join here is the failure AC22.2 names: an idle salesperson would read as absent.
        return salespeople.Select(person => CountFor(person, counts)).ToList();
    }

    public async Task<PageResult<LeadContact>> ReadContactsAsync(
        Caller caller,
        ReportMonth month,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        var leads = await source.ListLeadsForMonthAsync(caller, month, page, cancellationToken);
        var shifts = await source.ListShiftsAsync(cancellationToken);

        var contacts = leads.Items
            .Select(lead => new LeadContact(
                lead.Id,
                lead.OwnerEmployeeId,
                lead.Stage,
                FirstContactSpeed.WorkingHours(lead.CreatedAt, lead.FirstContactedAt, company, shifts)))
            .ToList();

        return new PageResult<LeadContact>(contacts, leads.Page, leads.Size, leads.Total);
    }

    public async Task<TargetView> ReadTargetAsync(Caller caller, CancellationToken cancellationToken = default)
    {
        var month = ReportMonth.Of(company.CompanyDate(clock.UtcNow));
        var target = await source.FindTargetAmountAsync(caller, month, cancellationToken);
        var revenue = await source.SumWonValueAsync(caller, month, cancellationToken);

        return new TargetView(
            month,
            target is null ? null : Money.Round(target.Value),
            Money.Round(revenue));
    }

    private static SalespersonCounts CountFor(SalespersonRef person, IReadOnlyList<OwnerStageCount> counts)
    {
        var won = 0;
        var open = 0;
        var lost = 0;

        foreach (var count in counts.Where(c => c.OwnerEmployeeId == person.EmployeeId))
        {
            if (count.Stage == Stages.Won)
            {
                won += count.Count;
            }
            else if (count.Stage == Stages.Lost)
            {
                lost += count.Count;
            }
            else if (OpenLeads.IsOpen(count.Stage))
            {
                open += count.Count;
            }
        }

        return new SalespersonCounts(person.EmployeeId, person.Name, won, open, lost);
    }
}
