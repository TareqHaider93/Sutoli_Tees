using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// The one implementation of <see cref="ILeadAssignmentService"/>: one SERIALIZABLE transaction
/// per call (ADR 0010), SQL Server deadlock (1205) answered 409 with nothing written, and the
/// notices written after the commit (ADR 0020 GR-053).
/// </summary>
public sealed class AssignmentService(
    SutoliTeesDbContext db,
    EligibilityQuery eligibility,
    Ranking ranking,
    NoticeWriter notices) : ILeadAssignmentService
{
    public async Task<Lead> CreateAndAssignAsync(LeadDraft draft, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var customerName = draft.CustomerName?.Trim();
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw ApiException.Unprocessable("customerName", "required", "A customer name is required.");
        }

        // Validate the rest of the draft before the transaction opens, so bad input never touches
        // the customers table even transiently (the transaction would roll it back).
        _ = Lead.Create(Guid.NewGuid(), null, draft.Quantity, draft.Sizes, draft.Colours, draft.Deadline, now, customerName);

        Lead? assigned = null;
        Guid? waitingFor = null;

        await InSerializableTransactionAsync(async () =>
        {
            // GR-043: the lead row is written first, with no owner, then assignment runs.
            var customer = await FindCustomerAsync(customerName, cancellationToken);
            var lead = Lead.Create(customer.Id, null, draft.Quantity, draft.Sizes, draft.Colours, draft.Deadline, now, customerName);
            db.Leads.Add(lead);
            await db.SaveChangesAsync(cancellationToken);

            var candidates = await eligibility.EligibleAsync(lead.Quantity, now, excludeEmployeeId: null, cancellationToken);
            var best = await ranking.BestAsync(candidates, cancellationToken);
            if (best is not null)
            {
                lead.AssignTo(best.Id, now);
                await db.SaveChangesAsync(cancellationToken);
                assigned = lead;
            }
            else
            {
                waitingFor = lead.Id;
            }
        }, cancellationToken);

        if (assigned is not null)
        {
            await notices.AssignmentAsync(assigned.Id, assigned.OwnerEmployeeId!.Value, now, cancellationToken);
            return assigned;
        }

        await notices.WaitingAsync(waitingFor!.Value, now, cancellationToken);
        return await db.Leads.AsNoTracking().SingleAsync(l => l.Id == waitingFor.Value, cancellationToken);
    }

    // Fully qualified: from inside SutoliTees.Domain.Assignment the bare name Attendance resolves
    // to the SutoliTees.Domain.Attendance namespace, not to the class of the same name in it.
    public async Task<SutoliTees.Domain.Attendance.Attendance> CheckInAndReleaseAsync(Guid employeeId, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var released = new List<(Guid LeadId, Guid OwnerId)>();

        var record = SutoliTees.Domain.Attendance.Attendance.CheckIn(employeeId, now);
        await InSerializableTransactionAsync(async () =>
        {
            db.Attendance.Add(record);
            await db.SaveChangesAsync(cancellationToken);

            // Every waiting lead is retried on every check-in, longest waiting first (GR-051).
            var waiting = await db.Leads
                .Where(l => l.OwnerEmployeeId == null && Stages.Open.Contains(l.Stage))
                .OrderBy(l => l.CreatedAt)
                .ThenBy(l => l.Id)
                .ToListAsync(cancellationToken);

            var used = new HashSet<Guid>();
            foreach (var lead in waiting)
            {
                var candidates = await eligibility.EligibleAsync(lead.Quantity, now, excludeEmployeeId: null, cancellationToken);
                var available = candidates.Where(c => !used.Contains(c.Id)).ToList();
                var best = await ranking.BestAsync(available, cancellationToken);
                if (best is null)
                {
                    continue;
                }

                lead.AssignTo(best.Id, now);
                used.Add(best.Id);
                released.Add((lead.Id, best.Id));
            }

            if (released.Count > 0)
            {
                await db.SaveChangesAsync(cancellationToken);
            }
        }, cancellationToken);

        foreach (var (leadId, ownerId) in released)
        {
            await notices.AssignmentAsync(leadId, ownerId, now, cancellationToken);
        }

        return record;
    }

    public async Task<MoveOutcome?> MoveDueAsync(Guid leadId, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        MoveOutcome? outcome = null;

        await InSerializableTransactionAsync(async () =>
        {
            var lead = await db.Leads.SingleOrDefaultAsync(l => l.Id == leadId, cancellationToken);
            if (lead is null || lead.Stage != Stages.New || lead.OwnerEmployeeId is null)
            {
                return;
            }

            var previousOwner = lead.OwnerEmployeeId.Value;
            var candidates = await eligibility.EligibleAsync(lead.Quantity, now, excludeEmployeeId: previousOwner, cancellationToken);
            var best = await ranking.BestAsync(candidates, cancellationToken);

            if (best is not null)
            {
                lead.AssignTo(best.Id, now);
                outcome = new MoveOutcome(leadId, previousOwner, best.Id);
            }
            else
            {
                lead.WaitForOwner();
                outcome = new MoveOutcome(leadId, previousOwner, null);
            }

            await db.SaveChangesAsync(cancellationToken);
        }, cancellationToken);

        return outcome;
    }

    private async Task InSerializableTransactionAsync(Func<Task> work, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await work();
            await transaction.CommitAsync(cancellationToken);
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            // ADR 0010: a deadlock victim rolls back, writes nothing, and answers 409, never 500.
            await transaction.RollbackAsync(cancellationToken);
            throw ApiException.Conflict("request", "conflict", "The request conflicted with another; try again.");
        }
    }

    private async Task<Customer> FindCustomerAsync(string trimmedName, CancellationToken cancellationToken)
    {
        var pattern = CustomerRepository.EscapeLike(trimmedName);
        var existing = await db.Customers
            .FirstOrDefaultAsync(
                c => EF.Functions.Like(c.Name, pattern, CustomerRepository.LikeEscapeCharacter),
                cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var customer = Customer.Create(trimmedName);
        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);
        return customer;
    }
}
