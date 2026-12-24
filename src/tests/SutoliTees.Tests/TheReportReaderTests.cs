using FluentAssertions;
using NSubstitute;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Reports;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// The two reads composed over the substituted source. The source is a seam because the `leads`
/// table carries neither the creation instant, the won instant nor the money amount the rulings
/// read, so there is no production implementation to run these against.
/// </summary>
public sealed class TheReportReaderTests
{
    private static readonly CompanyTimeZone Dhaka = new(CompanyTimeZone.DefaultId);

    private static readonly ReportMonth January = new(2027, 1);

    private static Caller SalesCaller() =>
        Caller.Of(Employee.Create("Salesperson One", Roles.Salesperson, false, "sales1"));

    private static (ReportReader Reader, IReportSource Source) ReaderWith(
        DateTimeOffset now,
        IReadOnlyList<SalespersonRef>? salespeople = null,
        IReadOnlyList<OwnerStageCount>? counts = null)
    {
        var source = Substitute.For<IReportSource>();
        var clock = Substitute.For<IClock>();

        clock.UtcNow.Returns(now);
        source.ListSalespeopleAsync(Arg.Any<Caller>(), Arg.Any<CancellationToken>())
            .Returns(salespeople ?? []);
        source.CountLeadsByOwnerAndStageAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns(counts ?? []);
        source.ListShiftsAsync(Arg.Any<CancellationToken>()).Returns([]);

        return (new ReportReader(source, Dhaka, clock), source);
    }

    // AC22.1 — per salesperson, the count of won, open and lost leads.
    [Fact]
    public async Task the_counts_are_split_into_won_open_and_lost()
    {
        var person = new SalespersonRef(Guid.NewGuid(), "Salesperson One");
        var (reader, _) = ReaderWith(
            Instant(2027, 1, 10),
            [person],
            [
                new OwnerStageCount(person.EmployeeId, Stages.Won, 2),
                new OwnerStageCount(person.EmployeeId, Stages.New, 1),
                new OwnerStageCount(person.EmployeeId, Stages.Contacted, 3),
                new OwnerStageCount(person.EmployeeId, Stages.Quotation, 4),
                new OwnerStageCount(person.EmployeeId, Stages.Lost, 5),
            ]);

        var rows = await reader.CountPerSalespersonAsync(SalesCaller(), January);

        rows.Should().ContainSingle().Which.Should().Be(
            new SalespersonCounts(person.EmployeeId, person.Name, Won: 2, Open: 8, Lost: 5));
    }

    // AC22.2 — a salesperson with no leads appears with zero for all three rather than missing.
    [Fact]
    public async Task a_salesperson_with_no_leads_appears_with_zero_for_all_three()
    {
        var idle = new SalespersonRef(Guid.NewGuid(), "Salesperson Two");
        var (reader, _) = ReaderWith(Instant(2027, 1, 10), [idle], []);

        var rows = await reader.CountPerSalespersonAsync(SalesCaller(), January);

        rows.Should().ContainSingle().Which.Should().Be(
            new SalespersonCounts(idle.EmployeeId, idle.Name, Won: 0, Open: 0, Lost: 0));
    }

    // AC22.1 — one salesperson's leads are never counted against another.
    [Fact]
    public async Task one_salespersons_leads_are_not_counted_against_another()
    {
        var first = new SalespersonRef(Guid.NewGuid(), "Salesperson One");
        var second = new SalespersonRef(Guid.NewGuid(), "Salesperson Two");
        var (reader, _) = ReaderWith(
            Instant(2027, 1, 10),
            [first, second],
            [new OwnerStageCount(first.EmployeeId, Stages.Won, 3)]);

        var rows = await reader.CountPerSalespersonAsync(SalesCaller(), January);

        rows.Single(r => r.EmployeeId == first.EmployeeId).Won.Should().Be(3);
        rows.Single(r => r.EmployeeId == second.EmployeeId).Won.Should().Be(0);
    }

    // AC23.2 — a lead never moved to contacted appears with no speed and is not dropped.
    [Fact]
    public async Task a_lead_never_contacted_stays_in_the_report_with_no_speed()
    {
        var lead = new LeadFact(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Stages.New,
            Value: null,
            CreatedAt: Instant(2027, 1, 10, 10),
            WonAt: null,
            FirstContactedAt: null);

        var source = Substitute.For<IReportSource>();
        source.ListLeadsForMonthAsync(
                Arg.Any<Caller>(),
                Arg.Any<ReportMonth>(),
                Arg.Any<PageQuery>(),
                Arg.Any<CancellationToken>())
            .Returns(new PageResult<LeadFact>([lead], 1, 20, 1));
        source.ListShiftsAsync(Arg.Any<CancellationToken>()).Returns([]);

        var reader = new ReportReader(source, Dhaka, Substitute.For<IClock>());

        var page = await reader.ReadContactsAsync(SalesCaller(), January, PageQuery.From(null, null, null));

        page.Items.Should().ContainSingle().Which.FirstContactHours.Should().BeNull();
        page.Total.Should().Be(1);
    }

    // AC24.1 and AC24.7 — the target is read for the current Dhaka month.
    [Fact]
    public async Task the_target_is_read_for_the_current_company_month()
    {
        // 18:30 UTC on 31 December is 00:30 on 1 January in Dhaka.
        var (reader, source) = ReaderWith(Instant(2026, 12, 31, 18, 30));
        source.FindTargetAmountAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns((decimal?)150000.00m);
        source.SumWonValueAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns(0m);

        var view = await reader.ReadTargetAsync(SalesCaller());

        view.Month.Should().Be(new ReportMonth(2027, 1));
        await source.Received(1).FindTargetAmountAsync(
            Arg.Any<Caller>(),
            new ReportMonth(2027, 1),
            Arg.Any<CancellationToken>());
    }

    // AC24.2 — won revenue is returned against the target.
    [Fact]
    public async Task the_won_revenue_is_returned_against_the_target()
    {
        var (reader, source) = ReaderWith(Instant(2027, 1, 10));
        source.FindTargetAmountAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns((decimal?)150000.00m);
        source.SumWonValueAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns(125000.50m);

        var view = await reader.ReadTargetAsync(SalesCaller());

        view.TargetAmount.Should().Be(150000.00m);
        view.WonRevenue.Should().Be(125000.50m);
    }

    // AC24.3 — no target set is a statement, never a misleading zero.
    [Fact]
    public async Task no_target_set_is_never_returned_as_a_zero()
    {
        var (reader, source) = ReaderWith(Instant(2027, 1, 10));
        source.FindTargetAmountAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns((decimal?)null);
        source.SumWonValueAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns(0m);

        var view = await reader.ReadTargetAsync(SalesCaller());

        view.TargetAmount.Should().BeNull();
    }

    // AC24.6 — GR-057: rounding is half away from zero and applied once, to the final figure.
    [Fact]
    public async Task the_final_figure_is_rounded_half_away_from_zero_and_no_intermediate_term_is()
    {
        var (reader, source) = ReaderWith(Instant(2027, 1, 10));
        source.FindTargetAmountAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns((decimal?)null);
        source.SumWonValueAsync(Arg.Any<Caller>(), Arg.Any<ReportMonth>(), Arg.Any<CancellationToken>())
            .Returns(0.005m);

        var view = await reader.ReadTargetAsync(SalesCaller());

        view.WonRevenue.Should().Be(0.01m);
    }

    private static DateTimeOffset Instant(int year, int month, int day, int hour = 12, int minute = 0) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);
}
