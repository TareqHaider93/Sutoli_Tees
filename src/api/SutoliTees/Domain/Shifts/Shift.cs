namespace SutoliTees.Domain.Shifts;

public sealed class Shift
{
    private Shift(string name, TimeOnly startTime, TimeOnly endTime)
    {
        Name = name;
        StartTime = startTime;
        EndTime = endTime;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    // Wall-clock Dhaka times, never UTC instants — GR-027. An instant is stored in UTC; a shift
    // is a definition of the company's day, so it carries no offset.
    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public static Shift Create(string? name, TimeOnly startTime, TimeOnly endTime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Shift(name, startTime, endTime);
    }
}
