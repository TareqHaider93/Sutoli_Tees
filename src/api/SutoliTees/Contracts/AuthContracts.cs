namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>POST /auth/login</c>: the employee's email address and password
/// (ADR 0023, ADR 0014). The two field names are the design's.
/// </summary>
public sealed record LoginRequest(string? Email, string? Password);

/// <summary>
/// The body of a successful sign-in: who is signed in, so the shell knows. No token is returned —
/// it rides only in the HttpOnly cookie (ADR 0023).
/// </summary>
public sealed record LoginResponse(Guid EmployeeId, string Name, string Role);
