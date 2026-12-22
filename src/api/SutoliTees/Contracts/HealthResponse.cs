namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>GET /health</c>. The compose health check greps for <c>"status":"ok"</c>, so
/// the property name and the value are part of the contract, not a detail.
/// </summary>
public sealed record HealthResponse
{
    public string Status { get; init; } = "ok";
}
