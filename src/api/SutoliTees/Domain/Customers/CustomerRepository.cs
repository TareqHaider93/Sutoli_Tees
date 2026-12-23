using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Domain.Customers;

public sealed class CustomerRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<Customer?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
}
