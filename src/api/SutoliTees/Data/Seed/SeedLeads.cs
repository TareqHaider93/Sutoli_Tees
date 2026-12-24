using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Data.Seed;

/// <summary>
/// The demo's leads (ADR 0025): one uncontacted lead owned by a checked-in salesperson whose
/// created_at is more than two working hours before seed time (the per-minute job moves it),
/// one 300-piece lead (the seniority gate), and one lead per remaining stage so the report, the
/// target screen and the list show real rows. The stage rows carry stage_changed_at in the
/// current Dhaka month because they move at the seed's instant. Each lead is seeded once.
/// </summary>
public sealed partial class Seeder
{
    private const decimal SeedWonAmount = 120000.00m;

    private async Task SeedLeadsAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var deadline = zone.CompanyDate(now).AddDays(14);

        var karim = await db.Employees.AsNoTracking().SingleAsync(e => e.Login == KarimEmail, cancellationToken);
        var rahim = await db.Employees.AsNoTracking().SingleAsync(e => e.Login == RahimEmail, cancellationToken);
        var nabila = await db.Employees.AsNoTracking().SingleAsync(e => e.Login == NabilaEmail, cancellationToken);
        var farhan = await db.Employees.AsNoTracking().SingleAsync(e => e.Login == FarhanEmail, cancellationToken);

        // 1. Overdue new lead: created more than two working hours before seed time (the job moves it).
        await EnsureLeadAsync(
            "Uttara Apparels",
            60,
            "M, L",
            "white, navy",
            deadline,
            karim.Id,
            createdOffset: WorkingHours.Subtract(now, TimeSpan.FromHours(2) + TimeSpan.FromMinutes(1)),
            cancellationToken);

        // 2. The 300-piece lead: the seniority gate sends it to a senior salesperson.
        await EnsureLeadAsync(
            "Mirpur Prints",
            300,
            "M, L, XL",
            "white, black",
            deadline.AddDays(7),
            karim.Id,
            createdOffset: now,
            cancellationToken);

        // 3. Contacted.
        await EnsureLeadAsync(
            "Gulshan Garments",
            120,
            "S, M, L",
            "grey",
            deadline.AddDays(3),
            rahim.Id,
            createdOffset: now,
            cancellationToken,
            lead => lead.MoveTo(Stages.Contacted, null, null, now));

        // 4. Quotation.
        await EnsureLeadAsync(
            "Dhanmondi Knitwear",
            80,
            "M, L, XL",
            "blue",
            deadline.AddDays(5),
            nabila.Id,
            createdOffset: now,
            cancellationToken,
            lead =>
            {
                lead.MoveTo(Stages.Contacted, null, null, now);
                lead.MoveTo(Stages.Quotation, null, null, now);
            });

        // 5. Won, with an amount.
        await EnsureLeadAsync(
            "Motijheel Textiles",
            150,
            "M, L",
            "white",
            deadline.AddDays(10),
            farhan.Id,
            createdOffset: now,
            cancellationToken,
            lead =>
            {
                lead.MoveTo(Stages.Contacted, null, null, now);
                lead.MoveTo(Stages.Quotation, null, null, now);
                lead.MoveTo(Stages.Won, null, SeedWonAmount, now);
            });

        // 6. Lost, with a reason.
        await EnsureLeadAsync(
            "Banani Fashions",
            40,
            "S, M",
            "black",
            deadline.AddDays(1),
            rahim.Id,
            createdOffset: now,
            cancellationToken,
            lead => lead.MoveTo(Stages.Lost, "Chose a cheaper printer", null, now));
    }

    private async Task EnsureLeadAsync(
        string customerName,
        int quantity,
        string sizes,
        string colours,
        DateOnly deadline,
        Guid ownerId,
        DateTimeOffset createdOffset,
        CancellationToken cancellationToken,
        Action<Lead>? move = null)
    {
        var already = await db.Leads.AsNoTracking()
            .Where(l => db.Customers.Any(c => c.Id == l.CustomerId && c.Name == customerName))
            .AnyAsync(cancellationToken);
        if (already)
        {
            return;
        }

        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Name == customerName, cancellationToken);
        if (customer is null)
        {
            customer = Customer.Create(customerName);
            db.Customers.Add(customer);
            await db.SaveChangesAsync(cancellationToken);
        }

        // The lead arrives new; a seeded stage row moves at the seed's instant so that
        // stage_changed_at falls in the current Dhaka month (ADR 0025).
        var lead = Lead.Create(customer.Id, ownerId, quantity, sizes, colours, deadline, createdOffset, customerName);
        move?.Invoke(lead);

        db.Leads.Add(lead);
        await db.SaveChangesAsync(cancellationToken);
    }
}
