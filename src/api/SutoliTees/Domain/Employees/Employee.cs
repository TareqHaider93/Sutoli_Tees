using SutoliTees.Auth;
using SutoliTees.Common;

namespace SutoliTees.Domain.Employees;

public sealed class Employee
{
    private Employee(string name, string role, bool isSenior, string login)
    {
        Name = name;
        Role = role;
        IsSenior = isSenior;
        Login = login;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Role { get; private set; }

    public bool IsSenior { get; private set; }

    public string Login { get; private set; }

    public static Employee Create(string name, string? role, bool isSenior, string login)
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

        return new Employee(name, role, isSenior, login);
    }
}
