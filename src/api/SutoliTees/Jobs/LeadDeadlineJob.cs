using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Assignment;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Notifications;

namespace SutoliTees.Jobs;

/// <summary>
/// The per-minute worker (bolt 004 design; ADR 0022 GR-008/GR-009): an in-process
/// <see cref="BackgroundService"/> on a one-minute <see cref="PeriodicTimer"/> that runs the
/// three idempotent duties in <see cref="LeadDeadlineDuties"/>. Registered outside the Testing
/// environment only; the tests call the duties directly.
/// </summary>
public sealed class LeadDeadlineJob(IServiceScopeFactory scopes, IClock clock, ILogger<LeadDeadlineJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var duties = scope.ServiceProvider.GetRequiredService<LeadDeadlineDuties>();
                await duties.RunOnceAsync(clock.UtcNow, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                // §Build item 11: logs never hold personal data — the exception type only.
                logger.LogError("The per-minute job tick failed with {ExceptionType}.", exception.GetType().Name);
            }
        }
    }
}

/// <summary>
/// The job's three duties (bolt 004 design §AssignmentJob), each idempotent per run:
/// (1) move due leads past their two-working-hour deadline; (2) close missed check-outs at shift
/// end; (3) write the missed follow-up notice once per lead-date pair.
/// </summary>
public sealed class LeadDeadlineDuties(
    SutoliTeesDbContext db,
    ILeadAssignmentService assignment,
    NoticeWriter notices,
    CompanyTimeZone zone)
{
    public async Task RunOnceAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        await MoveDueLeadsAsync(now, cancellationToken);
        await CloseMissedCheckOutsAsync(now, cancellationToken);
        await NoticeMissedFollowUpsAsync(now, cancellationToken);
    }

    private async Task MoveDueLeadsAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        var candidates = await db.Leads.AsNoTracking()
            .Where(l => l.Stage == Stages.New && l.OwnerEmployeeId != null)
            .Select(l => new { l.Id, OwnerId = l.OwnerEmployeeId!.Value })
            .ToListAsync(cancellationToken);

        foreach (var lead in candidates)
        {
            // The deadline starts at the assignment and restarts from zero on every reassignment:
            // it is the changed_at of the last history row for the current owner (GR-036).
            var assignedAt = await db.Set<OwnershipChange>().AsNoTracking()
                .Where(h => h.LeadId == lead.Id && h.OwnerEmployeeId == lead.OwnerId)
                .OrderByDescending(h => h.Sequence)
                .Select(h => (DateTimeOffset?)h.ChangedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (assignedAt is null || WorkClock.DueAt(assignedAt.Value) > now)
            {
                continue;
            }

            var outcome = await assignment.MoveDueAsync(lead.Id, now, cancellationToken);
            if (outcome is null)
            {
                continue;
            }

            await notices.ReassignmentAsync(lead.Id, outcome.PreviousOwnerEmployeeId, now, cancellationToken);
            if (outcome.NewOwnerEmployeeId is { } newOwner)
            {
                await notices.AssignmentAsync(lead.Id, newOwner, now, cancellationToken);
            }

            await notices.DeadlineMoveAsync(lead.Id, now, cancellationToken);
        }
    }

    private async Task CloseMissedCheckOutsAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        var open = await db.Attendance
            .Where(a => a.CheckedOutAt == null && a.State != AttendanceStates.Out)
            .ToListAsync(cancellationToken);

        if (open.Count == 0)
        {
            return;
        }

        var shifts = await db.Shifts.AsNoTracking().ToListAsync(cancellationToken);
        var changed = false;

        foreach (var record in open)
        {
            var day = zone.CompanyDate(record.CheckedInAt);
            DateTimeOffset? shiftEnd = null;
            foreach (var shift in shifts)
            {
                if (shift.RunsAt(day, record.CheckedInAt))
                {
                    shiftEnd = shift.IntervalOn(day).End;
                    break;
                }
            }

            // A record checked in outside any shift interval is not closed by this duty.
            if (shiftEnd is null || now < shiftEnd.Value)
            {
                continue;
            }

            record.CloseAtShiftEnd();
            changed = true;
        }

        if (changed)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task NoticeMissedFollowUpsAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        var todayDhaka = zone.CompanyDate(now);
        var overdue = await db.Leads.AsNoTracking()
            .Where(l => l.NextFollowUpDate != null
                && l.NextFollowUpDate < todayDhaka
                && Stages.Open.Contains(l.Stage))
            .Select(l => new { l.Id, FollowUpDate = l.NextFollowUpDate!.Value })
            .ToListAsync(cancellationToken);

        foreach (var lead in overdue)
        {
            // Once per lead-date pair: a follow-up notice already written on or after the
            // follow-up date's Dhaka midnight covers this date (ADR 0020 GR-067).
            var dateStartUtc = new DateTimeOffset(
                TimeZoneInfo.ConvertTimeToUtc(
                    lead.FollowUpDate.ToDateTime(TimeOnly.MinValue),
                    zone.Zone),
                TimeSpan.Zero);

            var alreadyNoticed = await db.Notifications.AsNoTracking().AnyAsync(
                n => n.LeadId == lead.Id
                    && n.Kind == NotificationKinds.FollowUp
                    && n.CreatedAt >= dateStartUtc,
                cancellationToken);

            if (!alreadyNoticed)
            {
                await notices.FollowUpMissedAsync(lead.Id, lead.FollowUpDate, now, cancellationToken);
            }
        }
    }
}
