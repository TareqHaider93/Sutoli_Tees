using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Data;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// The eligible candidates at <paramref name="now"/>: salespeople (never an operator) for whom
/// bolt 003's <see cref="AtWorkRule"/> holds, narrowed by the seniority gate — 100 pieces or more
/// goes to a senior salesperson only (ADR 0005; ADR 0015 GR-023; ADR 0017 GR-047). Eligibility is
/// global: the caller's scope never selects the owner (requirement 9).
/// </summary>
public sealed class EligibilityQuery(SutoliTeesDbContext db, AtWorkRule atWork)
{
    public const int SeniorThreshold = 100;

    public async Task<List<Employee>> EligibleAsync(
        int quantity,
        DateTimeOffset now,
        Guid? excludeEmployeeId,
        CancellationToken cancellationToken = default)
    {
        var salespeople = await db.Employees.AsNoTracking()
            .Where(e => e.Role == Roles.Salesperson)
            .ToListAsync(cancellationToken);

        var eligible = new List<Employee>();
        foreach (var employee in salespeople)
        {
            if (excludeEmployeeId is { } excluded && employee.Id == excluded)
            {
                continue;
            }

            if (quantity >= SeniorThreshold && !employee.IsSenior)
            {
                continue;
            }

            if (await atWork.IsAtWorkAsync(employee.Id, now, cancellationToken))
            {
                eligible.Add(employee);
            }
        }

        return eligible;
    }
}
