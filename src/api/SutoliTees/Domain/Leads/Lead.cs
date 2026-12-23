using SutoliTees.Common;

namespace SutoliTees.Domain.Leads;

public sealed class Lead
{
    private Lead(Guid customerId, Guid ownerEmployeeId, int quantity, string sizes, string colours, DateOnly deadline)
    {
        CustomerId = customerId;
        OwnerEmployeeId = ownerEmployeeId;
        Quantity = quantity;
        Sizes = sizes;
        Colours = colours;
        Deadline = deadline;
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    // The employee the lead belongs to, not the owner role.
    public Guid OwnerEmployeeId { get; private set; }

    public int Quantity { get; private set; }

    // Free text by the GR-055 ruling (2026-12-23), so only presence can be checked.
    public string Sizes { get; private set; }

    public string Colours { get; private set; }

    // A calendar date judged in Asia/Dhaka, by the GR-031 ruling (2026-12-23).
    public DateOnly Deadline { get; private set; }

    public static Lead Create(
        Guid customerId,
        Guid ownerEmployeeId,
        int? quantity,
        string? sizes,
        string? colours,
        DateOnly? deadline)
    {
        var missing = new List<ApiErrorField>();

        if (customerId == Guid.Empty)
        {
            missing.Add(Required("customerId", "A customer is required."));
        }

        if (quantity is null)
        {
            missing.Add(Required("quantity", "A quantity is required."));
        }

        if (string.IsNullOrWhiteSpace(sizes))
        {
            missing.Add(Required("sizes", "The sizes are required."));
        }

        if (string.IsNullOrWhiteSpace(colours))
        {
            missing.Add(Required("colours", "The colours are required."));
        }

        if (deadline is null)
        {
            missing.Add(Required("deadline", "A deadline is required."));
        }

        if (missing.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, missing);
        }

        return new Lead(customerId, ownerEmployeeId, quantity!.Value, sizes!, colours!, deadline!.Value);
    }

    private static ApiErrorField Required(string field, string message) => new(field, "required", message);
}
