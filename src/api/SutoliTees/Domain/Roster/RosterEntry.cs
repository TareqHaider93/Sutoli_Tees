using SutoliTees.Common;

namespace SutoliTees.Domain.Roster;

/// <summary>
/// One person, one Dhaka calendar date, one shift (ADR 0020 GR-064; ADR 0016). The date is stored
/// as a calendar date, not a weekday plus week.
/// </summary>
public sealed class RosterEntry
{
    private RosterEntry(Guid employeeId, DateOnly day, Guid shiftId)
    {
        EmployeeId = employeeId;
        Day = day;
        ShiftId = shiftId;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public DateOnly Day { get; private set; }

    public Guid ShiftId { get; private set; }

    public static RosterEntry Create(Guid? employeeId, DateOnly? day, Guid? shiftId)
    {
        var missing = new List<ApiErrorField>();

        if (employeeId is null || employeeId == Guid.Empty)
        {
            missing.Add(new ApiErrorField("employeeId", "required", "An employee is required."));
        }

        if (day is null)
        {
            missing.Add(new ApiErrorField("day", "required", "A day is required."));
        }

        if (shiftId is null || shiftId == Guid.Empty)
        {
            missing.Add(new ApiErrorField("shiftId", "required", "A shift is required."));
        }

        if (missing.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, missing);
        }

        return new RosterEntry(employeeId!.Value, day!.Value, shiftId!.Value);
    }
}
