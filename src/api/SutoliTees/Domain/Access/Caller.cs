using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The employee making a request. Built only from a stored employee, so a bare id cannot pose as
/// a caller. ADR 0011: until sign-in connects, the endpoint loads that employee from an explicit
/// parameter; afterwards the token's claim names them.
/// </summary>
/// <remarks>
/// It also holds the employee's role, read by the scope filter's three branches (ADR 0012). The role
/// always comes from the stored employee, never from a client-supplied value.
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
