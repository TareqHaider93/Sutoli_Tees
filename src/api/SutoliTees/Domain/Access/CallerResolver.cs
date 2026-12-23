using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Access;

/// <summary>
/// Builds the <see cref="Caller"/> from the signed-in principal: the token's <c>employee_id</c>
/// claim names the employee, and the stored record supplies the role (ADR 0014, ADR 0023).
/// </summary>
public sealed class CallerResolver(EmployeeRepository employees, IHttpContextAccessor http)
{
    /// <summary>
    /// Resolves the caller. No <c>employee_id</c> claim, or one naming no stored employee, is no
    /// valid credential: 401 (ADR 0018, design pass 4). The authorization middleware has already
    /// answered 401 for a route with no credential before the endpoint runs.
    /// </summary>
    public async Task<Caller> ResolveAsync(CancellationToken cancellationToken = default)
    {
        var raw = http.HttpContext?.User.FindFirst(TokenClaims.EmployeeId)?.Value;
        if (!Guid.TryParse(raw, out var id))
        {
            throw ApiException.Unauthorized();
        }

        var employee = await employees.FindAsync(id, cancellationToken);
        return employee is null ? throw ApiException.Unauthorized() : Caller.Of(employee);
    }
}
