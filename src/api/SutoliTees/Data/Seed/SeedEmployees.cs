using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Data.Seed;

/// <summary>
/// The demo's people (ADR 0022 GR-024; ADR 0025): one owner, one sales manager, five salespeople
/// (two senior) and six operators. Every account signs in with its <c>@example.com</c> address
/// and the shared demo password; the Identity user is linked to the employee through
/// <c>EmployeeId</c>. The names are fictional. Each person is created once.
/// </summary>
public sealed partial class Seeder
{
    public const string OwnerEmail = "owner@example.com";
    public const string ManagerEmail = "manager@example.com";
    public const string KarimEmail = "karim@example.com";
    public const string SalmaEmail = "salma@example.com";
    public const string RahimEmail = "rahim@example.com";
    public const string NabilaEmail = "nabila@example.com";
    public const string FarhanEmail = "farhan@example.com";

    private async Task SeedEmployeesAsync(CancellationToken cancellationToken)
    {
        await EnsureEmployeeAsync("Tareq Rahman", Roles.Owner, isSenior: false, OwnerEmail, manager: null, cancellationToken);

        var manager = await EnsureEmployeeAsync("Rina Akter", Roles.SalesManager, isSenior: false, ManagerEmail, manager: null, cancellationToken);

        // Two senior salespeople (Karim, Salma) and three junior; all in the one manager's team.
        await EnsureEmployeeAsync("Karim Ahmed", Roles.Salesperson, isSenior: true, KarimEmail, manager.Id, cancellationToken);
        await EnsureEmployeeAsync("Salma Akter", Roles.Salesperson, isSenior: true, SalmaEmail, manager.Id, cancellationToken);
        await EnsureEmployeeAsync("Rahim Uddin", Roles.Salesperson, isSenior: false, RahimEmail, manager.Id, cancellationToken);
        await EnsureEmployeeAsync("Nabila Islam", Roles.Salesperson, isSenior: false, NabilaEmail, manager.Id, cancellationToken);
        await EnsureEmployeeAsync("Farhan Hossain", Roles.Salesperson, isSenior: false, FarhanEmail, manager.Id, cancellationToken);

        // Six print operators, three per shift (the roster step places them).
        await EnsureEmployeeAsync("Jamal Uddin", Roles.Operator, isSenior: false, OperatorEmail(1), manager: null, cancellationToken);
        await EnsureEmployeeAsync("Kamal Hossain", Roles.Operator, isSenior: false, OperatorEmail(2), manager: null, cancellationToken);
        await EnsureEmployeeAsync("Sohel Rana", Roles.Operator, isSenior: false, OperatorEmail(3), manager: null, cancellationToken);
        await EnsureEmployeeAsync("Rubel Mia", Roles.Operator, isSenior: false, OperatorEmail(4), manager: null, cancellationToken);
        await EnsureEmployeeAsync("Hasan Mahmud", Roles.Operator, isSenior: false, OperatorEmail(5), manager: null, cancellationToken);
        await EnsureEmployeeAsync("Imran Khan", Roles.Operator, isSenior: false, OperatorEmail(6), manager: null, cancellationToken);
    }

    public static string OperatorEmail(int number) => $"operator{number}@example.com";

    private async Task<Employee> EnsureEmployeeAsync(
        string name,
        string role,
        bool isSenior,
        string login,
        Guid? manager,
        CancellationToken cancellationToken)
    {
        var existing = await db.Employees.SingleOrDefaultAsync(e => e.Login == login, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var employee = Employee.Create(name, role, isSenior, login, manager);
        db.Employees.Add(employee);
        await db.SaveChangesAsync(cancellationToken);

        if (await users.FindByEmailAsync(login) is null)
        {
            var user = new ApplicationUser { UserName = login, Email = login, EmployeeId = employee.Id };
            var created = await users.CreateAsync(user, DemoPassword);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException($"The demo account for {login} could not be created.");
            }
        }

        return employee;
    }
}
