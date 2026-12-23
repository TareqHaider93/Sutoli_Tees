using SutoliTees.Common;

namespace SutoliTees.Domain.Roster;

public sealed class RosterEntry
{
    private RosterEntry(Guid employeeId, Guid shiftId, DayOfWeek weekday, DateOnly weekStart)
    {
        EmployeeId = employeeId;
        ShiftId = shiftId;
        Weekday = weekday;
        WeekStart = weekStart;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public Guid ShiftId { get; private set; }

    public DayOfWeek Weekday { get; private set; }

    /// <summary>The Sunday that starts the week this entry belongs to (GR-028).</summary>
    public DateOnly WeekStart { get; private set; }

    /// <summary>The calendar date this entry resolves to, inside its own week.</summary>
    public DateOnly Date => RosterWeek.DateOf(Weekday, WeekStart);

    public static RosterEntry Create(Guid employeeId, Guid shiftId, DateOnly? date)
    {
        if (date is null)
        {
            throw ApiException.Unprocessable("date", "required", "A date is required.");
        }

        if (!RosterWeek.Contains(date.Value))
        {
            // Friday and Saturday lie outside every roster week (GR-028), so the date field is
            // invalid input and §Build item 8's 422 naming the bad field applies. This is the
            // module rule, not one of requirement 8's two refusals — those are GR-045.
            throw ApiException.Unprocessable("date", "not_a_working_day", "The roster covers Sunday to Thursday only.");
        }

        return new RosterEntry(employeeId, shiftId, date.Value.DayOfWeek, RosterWeek.Starting(date.Value));
    }
}
