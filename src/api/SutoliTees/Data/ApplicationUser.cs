using Microsoft.AspNetCore.Identity;

namespace SutoliTees.Data;

/// <summary>
/// The sign-in identity. instructions.md §Build item 7 requires passwords stored hashed;
/// ASP.NET Core Identity does that, and a hash never appears in a log or a response body.
/// </summary>
/// <remarks>
/// The login identifier is the email address, unique across employees (ADR 0014, GR-011);
/// <c>RequireUniqueEmail</c> is set in <c>Program.cs</c>.
/// </remarks>
public sealed class ApplicationUser : IdentityUser
{
    /// <summary>
    /// The employee record this login belongs to. Brief requirement 5 puts the login on the
    /// employee record, so the two are one row from the caller's point of view.
    /// </summary>
    public Guid EmployeeId { get; set; }
}

/// <summary>The role record. The role names are the four the brief supplies — see <see cref="Auth.Roles"/>.</summary>
public sealed class ApplicationRole : IdentityRole
{
    public ApplicationRole()
    {
    }

    public ApplicationRole(string roleName)
        : base(roleName)
    {
    }
}
