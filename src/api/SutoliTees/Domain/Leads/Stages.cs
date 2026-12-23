namespace SutoliTees.Domain.Leads;

/// <summary>
/// The five lead stages, spelled as SRS-003 spells them. No epic adds a sixth.
/// </summary>
public static class Stages
{
    public const string New = "new";
    public const string Contacted = "contacted";
    public const string Quotation = "quotation";
    public const string Won = "won";
    public const string Lost = "lost";

    public static readonly IReadOnlyList<string> All = [New, Contacted, Quotation, Won, Lost];
}
