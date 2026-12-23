using SutoliTees.Common;

namespace SutoliTees.Domain.Leave;

public sealed class LeaveRequest
{
    private LeaveRequest(Guid employeeId, DateOnly startDate, DateOnly endDate, int workingDayCount)
    {
        EmployeeId = employeeId;
        StartDate = startDate;
        EndDate = endDate;
        WorkingDayCount = workingDayCount;
        Status = LeaveStatus.Pending;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    /// <summary>The working days the span covers, counted once when the request is made.</summary>
    public int WorkingDayCount { get; private set; }

    public string Status { get; private set; }

    /// <summary>MR-5: only approved leave makes a person absent.</summary>
    public bool MakesPersonAbsent => Status == LeaveStatus.Approved;

    public static LeaveRequest Create(Guid employeeId, DateOnly? startDate, DateOnly? endDate)
    {
        var missing = new List<ApiErrorField>();

        if (startDate is null)
        {
            missing.Add(new ApiErrorField("start", "required", "A start date is required."));
        }

        if (endDate is null)
        {
            missing.Add(new ApiErrorField("end", "required", "An end date is required."));
        }

        if (missing.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, missing);
        }

        if (endDate!.Value < startDate!.Value)
        {
            throw ApiException.Unprocessable("end", "before_start", "The end cannot be earlier than the start.");
        }

        return new LeaveRequest(employeeId, startDate!.Value, endDate!.Value, WorkingDays.Count(startDate.Value, endDate.Value));
    }

    /// <summary>AC10.2: a pending request becomes approved. Refusing a second decision is not ruled.</summary>
    public void Approve() => Status = LeaveStatus.Approved;
}
