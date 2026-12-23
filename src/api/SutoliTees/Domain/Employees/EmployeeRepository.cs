using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Domain.Employees;

public sealed class EmployeeRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        db.Employees.Add(employee);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<Employee?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Employees.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
}
