namespace SutoliTees.Auth;

/// <summary>
/// The four roles the brief names, spelled exactly as it spells them: owner, sales manager,
/// salesperson, operator. No role is added and none is renamed.
/// </summary>
/// <remarks>
/// **Which actions each role may take is open — GR-012.** The brief names the roles and
/// instructions.md §Build item 7 requires each role to be allowed only its own actions, but no
/// role-to-action matrix is given. Nothing here asserts one.
/// </remarks>
public static class Roles
{
    public const string Owner = "owner";
    public const string SalesManager = "sales manager";
    public const string Salesperson = "salesperson";
    public const string Operator = "operator";

    public static readonly IReadOnlyList<string> All = [Owner, SalesManager, Salesperson, Operator];
}

/// <summary>
/// The claim names a token carries. They are read with the handler's inbound claim mapping
/// switched off, otherwise "role" would be rewritten to a schema URI and the role lookup would
/// find nothing.
/// </summary>
public static class TokenClaims
{
    public const string Role = "role";
    public const string EmployeeId = "employee_id";
}
