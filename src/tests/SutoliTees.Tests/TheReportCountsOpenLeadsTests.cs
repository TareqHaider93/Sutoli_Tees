using FluentAssertions;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Reports;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// GR-035: a lead is open in new, contacted and quotation; won and lost are closed. The same three
/// stages are the assignment rule's fewest-open ranking, so the report and the assignment cannot
/// count differently.
/// </summary>
public sealed class TheReportCountsOpenLeadsTests
{
    // AC22.6
    [Theory]
    [InlineData(Stages.New, true)]
    [InlineData(Stages.Contacted, true)]
    [InlineData(Stages.Quotation, true)]
    [InlineData(Stages.Won, false)]
    [InlineData(Stages.Lost, false)]
    public void only_new_contacted_and_quotation_count_as_open(string stage, bool expected)
    {
        OpenLeads.IsOpen(stage).Should().Be(expected);
    }

    // AC22.6 — the report and the assignment rule share one definition, so a stage the SRS does
    // not name is not silently treated as open.
    [Fact]
    public void a_stage_the_srs_does_not_name_is_not_open()
    {
        OpenLeads.IsOpen("negotiating").Should().BeFalse();
    }
}
