using SutoliTees.Common;

namespace SutoliTees.Domain.Customers;

public sealed class Customer
{
    private Customer(string name)
    {
        Name = name;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public static Customer Create(string? name)
    {
        // Required by a ruling at the bolt 001 pass 2 model checkpoint (2026-12-23); no criterion states it.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw ApiException.Unprocessable("name", "required", "A customer name is required.");
        }

        return new Customer(name);
    }
}
