using Microsoft.AspNetCore.Authorization;
using SutoliTees.Auth;

namespace SutoliTees.Endpoints;

/// <summary>
/// ADR 0013's role-to-action matrix as named authorization policies: one policy per distinct
/// allowed-role set (design, pass 4). The policy decides only allow vs deny — a deny answers 403
/// (ADR 0018). Scope is the query's job (ADR 0012): a record outside it answers 404.
/// </summary>
public static class RoutePolicies
{
    /// <summary>ADR 0013: <c>POST /leads</c>, <c>PATCH /leads/{id}/stage</c>.</summary>
    public const string OwnerManagerSalesperson = "owner_manager_salesperson";

    /// <summary>ADR 0013: <c>POST /leave-requests</c>, check-in, check-out, <c>GET /roster</c>.</summary>
    public const string AllRoles = "all_roles";

    /// <summary>ADR 0013: <c>POST /leave-requests/{id}/approve</c>, <c>POST /roster-entries</c>, <c>GET /reports/leads</c>.</summary>
    public const string OwnerManager = "owner_manager";

    /// <summary>ADR 0013: <c>GET /targets/me</c>.</summary>
    public const string SalesManagerSalesperson = "sales_manager_salesperson";

    public static IServiceCollection AddRoutePolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            Add(options, OwnerManagerSalesperson, Roles.Owner, Roles.SalesManager, Roles.Salesperson);
            Add(options, AllRoles, Roles.Owner, Roles.SalesManager, Roles.Salesperson, Roles.Operator);
            Add(options, OwnerManager, Roles.Owner, Roles.SalesManager);
            Add(options, SalesManagerSalesperson, Roles.SalesManager, Roles.Salesperson);
        });

        return services;
    }

    private static void Add(AuthorizationOptions options, string name, params string[] roles) =>
        options.AddPolicy(name, policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim(TokenClaims.Role, roles));
}
