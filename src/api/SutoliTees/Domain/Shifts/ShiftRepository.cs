using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Domain.Shifts;

public sealed class ShiftRepository(SutoliTeesDbContext db)
{
    public Task<List<Shift>> ListAllAsync(CancellationToken cancellationToken = default) =>
        db.Shifts.AsNoTracking().OrderBy(s => s.StartAt).ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Shifts.AsNoTracking().AnyAsync(s => s.Id == id, cancellationToken);
}
