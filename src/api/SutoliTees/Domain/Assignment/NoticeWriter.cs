using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Data;
using SutoliTees.Domain.Notifications;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// Writes one <c>notifications</c> row per recipient, after the assignment transaction has
/// committed, never inside it (ADR 0010; ADR 0020 GR-053). The wording of a body and the kind
/// values are the implementer's choice (ADR 0020 "Left open").
/// </summary>
public sealed class NoticeWriter(SutoliTeesDbContext db)
{
    public Task AssignmentAsync(Guid leadId, Guid recipientEmployeeId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        WriteAsync(leadId, recipientEmployeeId, NotificationKinds.Assigned, "A lead has been assigned to you.", now, cancellationToken);

    public Task ReassignmentAsync(Guid leadId, Guid previousOwnerEmployeeId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        WriteAsync(leadId, previousOwnerEmployeeId, NotificationKinds.Reassigned, "A lead has moved to another salesperson.", now, cancellationToken);

    public Task WaitingAsync(Guid leadId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        WriteToManagersAsync(leadId, NotificationKinds.Waiting, "A lead is waiting: nobody was eligible.", now, cancellationToken);

    public Task DeadlineMoveAsync(Guid leadId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        WriteToManagersAsync(leadId, NotificationKinds.Deadline, "A lead passed its two-working-hour deadline and was moved.", now, cancellationToken);

    public Task FollowUpMissedAsync(Guid leadId, DateOnly followUpDate, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        WriteToManagersAsync(
            leadId,
            NotificationKinds.FollowUp,
            $"A lead's follow-up date {followUpDate:yyyy-MM-dd} passed while the lead was still open.",
            now,
            cancellationToken);

    private async Task WriteToManagersAsync(
        Guid leadId,
        string kind,
        string body,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var managers = await db.Employees.AsNoTracking()
            .Where(e => e.Role == Roles.SalesManager)
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        foreach (var managerId in managers)
        {
            db.Notifications.Add(Notification.Create(managerId, leadId, kind, body, now));
        }

        if (managers.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task WriteAsync(
        Guid leadId,
        Guid recipientEmployeeId,
        string kind,
        string body,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        db.Notifications.Add(Notification.Create(recipientEmployeeId, leadId, kind, body, now));
        await db.SaveChangesAsync(cancellationToken);
    }
}
