namespace SutoliTees.Contracts;

/// <summary>
/// <c>GET /targets/me</c> (ADR 0025): plain decimal text, invariant dot, two decimals, no sign or
/// grouping — the client's taka pipe adds those (GR-058). <c>Target</c> is null when no row
/// exists (AC24.3).
/// </summary>
public sealed record MonthlyTargetResponse(string Month, string? Target, string WonRevenue);
