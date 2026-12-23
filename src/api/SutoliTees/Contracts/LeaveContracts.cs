using SutoliTees.Domain.Leave;

namespace SutoliTees.Contracts;

/// <summary>The body of <c>POST /leave-requests</c>: the dates the employee names, as yyyy-MM-dd.</summary>
public sealed record CreateLeaveRequest(string? Start, string? End);

public sealed record LeaveRequestResponse(
    Guid Id,
    Guid EmployeeId,
    DateOnly Start,
    DateOnly End,
    string Status,
    int WorkingDays)
{
    public static LeaveRequestResponse From(LeaveRequest request) => new(
        request.Id,
        request.EmployeeId,
        request.StartDate,
        request.EndDate,
        request.Status,
        request.WorkingDays);
}
