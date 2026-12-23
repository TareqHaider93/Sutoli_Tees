using SutoliTees.Common;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Access;

/// <summary>
/// Turns the caller's explicit employee id into a <see cref="Caller"/>. ADR 0011: until sign-in
/// connects, the id is taken as given; the token's employee_id claim replaces it, and only this
/// class changes.
/// </summary>
public sealed class CallerResolver(EmployeeRepository employees)
{
    public const string Header = "X-Employee-Id";

    /// <returns>The caller, or null when no employee has that id.</returns>
    public async Task<Caller?> ResolveAsync(string? employeeId, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(employeeId, out var id))
        {
            throw ApiException.Unprocessable(Header, "required", "Name the calling employee in the X-Employee-Id header.");
        }

        var employee = await employees.FindAsync(id, cancellationToken);
        return employee is null ? null : Caller.Of(employee);
    }
}
