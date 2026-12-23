using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The employee making a request. Built only from a stored employee, so a bare id cannot pose as
/// a caller. ADR 0014, ADR 0023: the cookie-borne token's employee_id claim names them, and
/// CallerResolver loads the stored record.
/// </summary>
/// <remarks>
/// It also holds the employee's role, read by the scope filter's three branches (ADR 0012). The role
/// always comes from the stored employee, never from the token's role claim or a client value.
/// </remarks>
public sealed class Caller
{
    private Caller(Guid employeeId, string role)
    {
        EmployeeId = employeeId;
        Role = role;
    }

    public Guid EmployeeId { get; }

    public string Role { get; }

    public static Caller Of(Employee employee) => new(employee.Id, employee.Role);
}
