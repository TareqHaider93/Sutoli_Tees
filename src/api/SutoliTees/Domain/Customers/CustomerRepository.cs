using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Access;

namespace SutoliTees.Domain.Customers;

public sealed class CustomerRepository(SutoliTeesDbContext db)
{
    private const string LikeEscape = "\\";

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<Customer?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    /// <remarks>
    /// LIKE rather than Contains: SQLite turns Contains into a case-sensitive instr(), while LIKE
    /// ignores case there and follows the column's collation on SQL Server, so English search
    /// ignores case on both (ruling 2026-12-23).
    /// </remarks>
    public async Task<PageResult<Customer>> SearchAsync(
        string? text,
        Caller caller,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw ApiException.Unprocessable("search", "required", "Type part of a customer's name to search for.");
        }

        var pattern = $"%{EscapeLike(text)}%";
        var matches = db.Customers.AsNoTracking()
            .VisibleTo(db.Leads, db.Employees, caller)
            .Where(c => EF.Functions.Like(c.Name, pattern, LikeEscape));

        // By name is a proposal; the default sort is still open under GR-079.
        var items = await matches
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip(page.Skip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new PageResult<Customer>(items, page.Page, page.Size, await matches.CountAsync(cancellationToken));
    }

    // A name holding %, _ or [ is searched for literally, not as a wildcard. Public so the lead
    // list's customer-name search escapes the same way (ADR 0025).
    public static string EscapeLike(string text) =>
        text.Replace(LikeEscape, LikeEscape + LikeEscape)
            .Replace("%", LikeEscape + "%")
            .Replace("_", LikeEscape + "_")
            .Replace("[", LikeEscape + "[");

    /// <summary>The LIKE escape character the provider accepts with <see cref="EscapeLike"/>.</summary>
    public const string LikeEscapeCharacter = LikeEscape;
}
