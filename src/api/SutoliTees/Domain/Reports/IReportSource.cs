using SutoliTees.Common;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Domain.Reports;

/// <summary>One salesperson the report covers, whether or not they hold a lead.</summary>
public sealed record SalespersonRef(Guid EmployeeId, string Name);

/// <summary>
/// One salesperson's leads in one stage for the month. An aggregate rather than the leads
/// themselves, so a growing month cannot return an unbounded list.
/// </summary>
public sealed record OwnerStageCount(Guid OwnerEmployeeId, string Stage, int Count);

/// <summary>
/// The reads this bolt's two endpoints need, behind one seam. The scope rule runs inside the
/// implementation, never in a caller — ADR 0003.
/// </summary>
/// <remarks>
/// <para>
/// <b>There is no production implementation.</b> <see cref="ListLeadsForMonthAsync"/> needs the
/// instant a lead was won, and <see cref="LeadFact"/> needs the instant it was created and its
/// money amount; none of the three is on the `leads` table. Until they are, the reader is tested
/// against a substituted source and no endpoint is mapped.
/// </para>
/// <para>
/// <b>Which leads belong to a month is not ruled for a lead that was never won.</b> GR-029 counts
/// a lead in the month it was won, which places a won lead and leaves an open or a lost one
/// unplaced, so the report's open and lost counts have no defined input. The methods below take
/// the month as a parameter and do not decide which leads it selects.
/// </para>
/// </remarks>
public interface IReportSource
{
    Task<IReadOnlyList<SalespersonRef>> ListSalespeopleAsync(
        Caller caller,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OwnerStageCount>> CountLeadsByOwnerAndStageAsync(
        Caller caller,
        ReportMonth month,
        CancellationToken cancellationToken = default);

    Task<PageResult<LeadFact>> ListLeadsForMonthAsync(
        Caller caller,
        ReportMonth month,
        PageQuery page,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Shift>> ListShiftsAsync(CancellationToken cancellationToken = default);

    /// <summary>The caller's own target for the month, or null when none is set — never a zero.</summary>
    Task<decimal?> FindTargetAmountAsync(
        Caller caller,
        ReportMonth month,
        CancellationToken cancellationToken = default);

    Task<decimal> SumWonValueAsync(
        Caller caller,
        ReportMonth month,
        CancellationToken cancellationToken = default);
}
