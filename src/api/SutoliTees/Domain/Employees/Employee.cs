using SutoliTees.Auth;
using SutoliTees.Common;

namespace SutoliTees.Domain.Employees;

public sealed class Employee
{
    private Employee(string name, string role, bool isSenior, string login, Guid? managerEmployeeId)
    {
        Name = name;
        Role = role;
        IsSenior = isSenior;
        Login = login;
        ManagerEmployeeId = managerEmployeeId;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Role { get; private set; }

    public bool IsSenior { get; private set; }

    public string Login { get; private set; }

    // Nullable and self-referencing: an employee whose manager column names a sales manager is in
    // that manager's team; one with no manager is in no team (ADR 0012, GR-014).
    public Guid? ManagerEmployeeId { get; private set; }

    public static Employee Create(string name, string? role, bool isSenior, string login, Guid? managerEmployeeId = null)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            throw ApiException.Unprocessable("role", "required", "A role is required.");
        }

        // Ordinal: the brief spells each role one way, so "Sales Manager" is not "sales manager".
        if (!Roles.All.Contains(role, StringComparer.Ordinal))
        {
            throw ApiException.Unprocessable(
                "role",
                "out_of_range",
                "The role must be owner, sales manager, salesperson or operator.");
        }

        return new Employee(name, role, isSenior, login, managerEmployeeId);
    }
}
