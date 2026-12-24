using SutoliTees.Common;

namespace SutoliTees.Domain.Targets;

/// <summary>
/// One salesperson's monthly target: one row per employee per calendar month (GR-060; ADR 0019;
/// ADR 0025). The month is <c>yyyy-MM</c> in Asia/Dhaka; the amount is taka, never a float
/// (GR-057).
/// </summary>
public sealed class Target
{
    private Target(Guid employeeId, string month, decimal amount)
    {
        EmployeeId = employeeId;
        Month = month;
        Amount = amount;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string Month { get; private set; }

    public decimal Amount { get; private set; }

    public static Target Set(Guid employeeId, string? month, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(month) || !MonthParser.IsMonth(month))
        {
            throw ApiException.Unprocessable("month", "out_of_range", "The month must be yyyy-MM.");
        }

        return new Target(employeeId, month, amount);
    }

    public void ChangeAmount(decimal amount)
    {
        Amount = amount;
    }
}
