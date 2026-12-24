namespace SutoliTees.Contracts;

/// <summary>
/// <c>GET /reports/leads?month=</c> (ADR 0025): the month's salespeople rows (never paged, zero
/// rows kept) and the month's whole first-contact list (not paged).
/// </summary>
public sealed record LeadReportResponse(
    string Month,
    IReadOnlyList<SalespersonReportRow> Salespeople,
    IReadOnlyList<FirstContactRow> FirstContacts);

public sealed record SalespersonReportRow(Guid EmployeeId, string Name, int Won, int Open, int Lost);

/// <summary><c>speed</c> is ready-made text or null when the lead was never contacted.</summary>
public sealed record FirstContactRow(Guid LeadId, string CustomerName, string? Speed);
