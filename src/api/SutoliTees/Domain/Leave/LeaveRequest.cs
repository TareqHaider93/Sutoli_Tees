using SutoliTees.Common;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Domain.Leave;

/// <summary>
/// A leave request: a named start and end, counted in working days (ADR 0001) and created pending.
/// Approval touches this table alone and moves no lead (ADR 0017 GR-040).
/// </summary>
public sealed class LeaveRequest
{
    // EF Core binds a constructor parameter to a mapped property by name, so the parameters are
    // named after the properties: StartDate and EndDate, not start and end.
    private LeaveRequest(Guid employeeId, DateOnly startDate, DateOnly endDate, int workingDays)
    {
        EmployeeId = employeeId;
        StartDate = startDate;
        EndDate = endDate;
        Status = LeaveStatus.Pending;
        WorkingDays = workingDays;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public string Status { get; private set; }

    public int WorkingDays { get; private set; }

    public static LeaveRequest Create(Guid employeeId, DateOnly? start, DateOnly? end)
    {
        var missing = new List<ApiErrorField>();

        if (start is null)
        {
            missing.Add(new ApiErrorField("start", "required", "A start date is required."));
        }

        if (end is null)
        {
            missing.Add(new ApiErrorField("end", "required", "An end date is required."));
        }

        if (missing.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, missing);
        }

        if (end < start)
        {
            // AC10.4: field `end` is ruled. PENDING (design waiting item 5): the code word is not
            // ruled; out_of_range is the existing contract vocabulary's proposal until it is.
            throw ApiException.Unprocessable("end", "out_of_range", "The end date cannot be earlier than the start date.");
        }

        var workingDays = WorkingDayCalendar.CountWorkingDays(start!.Value, end!.Value);
        return new LeaveRequest(employeeId, start.Value, end.Value, workingDays);
    }

    public void Approve()
    {
        // PENDING (design waiting item 6): only pending → approved is drawn (uml.md §2), and what
        // approving a non-pending request answers is not ruled. Any other state is left unchanged.
        if (Status == LeaveStatus.Pending)
        {
            Status = LeaveStatus.Approved;
        }
    }
}
