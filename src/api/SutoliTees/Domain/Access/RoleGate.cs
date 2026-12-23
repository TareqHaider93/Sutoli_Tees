using SutoliTees.Common;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The role-to-action check (ADR 0013). A role that may not call the route at all answers 403
/// (ADR 0018). A record outside the caller's scope is a different answer — 404, from the query.
/// </summary>
public static class RoleGate
{
    public static void EnsureAllowed(Caller caller, params string[] allowedRoles)
    {
        if (!allowedRoles.Contains(caller.Role, StringComparer.Ordinal))
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "authorization",
                "forbidden",
                "This action is not allowed for your role.");
        }
    }
}
