using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Reports;

/// <summary>
/// GR-035: a lead is open in `new`, `contacted` and `quotation`; `won` and `lost` are closed. The
/// same three stages are the assignment rule's fewest-open ranking, so the report and the
/// assignment cannot count differently.
/// </summary>
public static class OpenLeads
{
    private static readonly IReadOnlyList<string> OpenStages = [Stages.New, Stages.Contacted, Stages.Quotation];

    public static bool IsOpen(string stage) => OpenStages.Contains(stage, StringComparer.Ordinal);
}
