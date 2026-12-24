using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// The seam bolts 002 (POST /leads), 003 (check-in) and the job call (bolt 004 design §"Seams").
/// The one implementation opens one SERIALIZABLE transaction per call (ADR 0010) and writes its
/// notices after the commit.
/// </summary>
public interface ILeadAssignmentService
{
    /// <summary>
    /// Stores the lead with no owner and assigns it to the best eligible salesperson, all inside
    /// one SERIALIZABLE transaction (GR-043; ADR 0010). Returns the lead as stored: owned, or
    /// waiting when nobody is eligible (GR-049).
    /// </summary>
    Task<Lead> CreateAndAssignAsync(LeadDraft draft, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the check-in record and releases every waiting lead the salespeople at work now can
    /// take — longest waiting first, one lead per salesperson per call — inside one SERIALIZABLE
    /// transaction (ADR 0017 GR-050/GR-051; AC18.4–AC18.6).
    /// </summary>
    /// <remarks>
    /// The return type is spelled out: inside this namespace the simple name <c>Attendance</c>
    /// binds to the namespace <c>SutoliTees.Domain.Attendance</c> before any using directive,
    /// which is CS0118.
    /// </remarks>
    Task<SutoliTees.Domain.Attendance.Attendance> CheckInAndReleaseAsync(Guid employeeId, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves one due lead (stage new, deadline passed) to another eligible salesperson, excluding
    /// the current owner; nobody else eligible leaves it waiting with no owner (GR-037; GR-042;
    /// GR-038). Returns null when the lead is no longer due (already moved, contacted or
    /// waiting), so the job's repeated run is a no-op.
    /// </summary>
    Task<MoveOutcome?> MoveDueAsync(Guid leadId, DateTimeOffset now, CancellationToken cancellationToken = default);
}
