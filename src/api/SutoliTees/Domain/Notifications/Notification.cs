namespace SutoliTees.Domain.Notifications;

/// <summary>
/// The short discriminator a <see cref="Notification"/> row carries (ADR 0020 GR-053; ADR 0025).
/// The values are the implementer's choice; the wording of a body is written by the server at
/// the event.
/// </summary>
public static class NotificationKinds
{
    public const string Assigned = "assigned";
    public const string Reassigned = "reassigned";
    public const string Waiting = "waiting";
    public const string Deadline = "deadline";
    public const string FollowUp = "follow_up";
}

/// <summary>
/// One notice for one recipient: who is told, about which lead, what happened, and when
/// (ADR 0020 GR-053; ADR 0025). No route reads or marks them yet (GR-066).
/// </summary>
public sealed class Notification
{
    // EF Core binds a constructor parameter to a mapped property by name, so the moment is
    // createdAt: a parameter called `now` matches no property and the model fails to finalise.
    private Notification(Guid employeeId, Guid? leadId, string kind, string body, DateTimeOffset createdAt)
    {
        EmployeeId = employeeId;
        LeadId = leadId;
        Kind = kind;
        Body = body;
        CreatedAt = createdAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public Guid? LeadId { get; private set; }

    public string Kind { get; private set; }

    public string Body { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Set on marking read; no delete (GR-053). No route writes it yet.
    public DateTimeOffset? ReadAt { get; private set; }

    public static Notification Create(
        Guid employeeId,
        Guid? leadId,
        string kind,
        string body,
        DateTimeOffset now) =>
        new(employeeId, leadId, kind, body, now);
}
