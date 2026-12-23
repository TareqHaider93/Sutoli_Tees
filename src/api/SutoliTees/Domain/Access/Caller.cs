using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The employee making a request. Built only from a stored employee, so a bare id cannot pose as
/// a caller. ADR 0011: until sign-in connects, the endpoint loads that employee from an explicit
/// parameter; afterwards the token's claim names them.
/// </summary>
public sealed class Caller
{
    private Caller(Guid employeeId) => EmployeeId = employeeId;

    public Guid EmployeeId { get; }

    public static Caller Of(Employee employee) => new(employee.Id);
}
