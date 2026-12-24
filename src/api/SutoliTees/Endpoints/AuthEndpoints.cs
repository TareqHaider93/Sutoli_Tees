using Microsoft.AspNetCore.Identity;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Endpoints;

/// <summary>
/// The sign-in routes. <c>POST /auth/login</c> (ADR 0023, GR-089) and <c>POST /auth/logout</c>
/// (ADR 0026) are infrastructure like <c>/health</c>: anonymous, and they set or clear the JWT's
/// HttpOnly cookie. <c>GET /auth/me</c> (ADR 0026) answers who that cookie names, and carries the
/// same check as every business route.
/// </summary>
public static class AuthEndpoints
{
    public static IServiceCollection AddAuthEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<EmployeeRepository>()
            .AddScoped<CallerResolver>();

    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/login", LoginAsync)
            .AllowAnonymous()
            .WithTags("Auth")
            .WithName("Login")
            .WithSummary("Signs in with email address and password; the JWT is set in an HttpOnly cookie, never in the body.")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/auth/logout", Logout)
            .AllowAnonymous()
            .WithTags("Auth")
            .WithName("Logout")
            .WithSummary("Clears the sign-in cookie. Answers 204 whether or not anyone was signed in.")
            .Produces(StatusCodes.Status204NoContent);

        app.MapGet("/auth/me", MeAsync)
            .RequireAuthorization(RoutePolicies.AllRoles)
            .WithTags("Auth")
            .WithName("Me")
            .WithSummary("Who the cookie names: the signed-in employee's identifier, name and role. No token.")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized);
    }

    private static IResult Logout(IHttpContextAccessor http, IHostEnvironment environment)
    {
        // ADR 0026: the server clears the cookie, with the flags it was set with — a delete that
        // names another path or another SameSite leaves the original cookie in place.
        var secure = !environment.IsDevelopment() && !environment.IsEnvironment("Testing");
        http.HttpContext!.Response.Cookies.Delete(
            AuthCookie.Name, AuthCookie.Options(secure, DateTimeOffset.UnixEpoch));

        return Results.NoContent();
    }

    private static async Task<IResult> MeAsync(
        CallerResolver callers,
        EmployeeRepository employees,
        CancellationToken cancellationToken)
    {
        // ADR 0026: the token's employee_id claim names the employee and the stored record supplies
        // the name and the role, exactly as sign-in does. No email, password or token is answered.
        var caller = await callers.ResolveAsync(cancellationToken);
        var employee = await employees.FindAsync(caller.EmployeeId, cancellationToken)
            ?? throw ApiException.Unauthorized();

        return Results.Ok(new LoginResponse(employee.Id, employee.Name, employee.Role));
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest? request,
        SignInManager<ApplicationUser> signIn,
        UserManager<ApplicationUser> users,
        JwtTokenService tokens,
        EmployeeRepository employees,
        IHttpContextAccessor http,
        IHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        var errors = new List<ApiErrorField>();
        if (string.IsNullOrWhiteSpace(request?.Email))
        {
            errors.Add(new ApiErrorField("email", "required", "The email address is required."));
        }

        if (string.IsNullOrEmpty(request?.Password))
        {
            errors.Add(new ApiErrorField("password", "required", "The password is required."));
        }

        if (errors.Count > 0)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, errors);
        }

        var email = request!.Email!;
        var password = request.Password!;

        // ADR 0014 (GR-011): the login identifier is the employee's email address, unique across
        // employees. An unknown email answers the same 401 as a wrong password (ADR 0023, AC2.5).
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            throw ApiException.Unauthorized();
        }

        // ADR 0014 ratifies a lockout after 5 failed attempts. The lockout *duration* is PENDING
        // GR-010 (not ruled), so no number is set here and Identity's own default applies.
        var check = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (!check.Succeeded)
        {
            // Wrong password and locked account answer the same 401 as an unknown email — no
            // information leak (design: locked account answers as a failed sign-in).
            throw ApiException.Unauthorized();
        }

        // ADR 0023: an employee_id claim naming no stored employee is no valid credential.
        var employee = await employees.FindAsync(user.EmployeeId, cancellationToken)
            ?? throw ApiException.Unauthorized();

        // Design: the claim is the identity, the stored record supplies the role.
        var (token, expiresAt) = tokens.Issue(employee.Id.ToString(), employee.Role);

        // ADR 0023: Secure on the deployed host where nginx terminates TLS; off for the local
        // development and test runs, which are plain HTTP.
        var secure = !environment.IsDevelopment() && !environment.IsEnvironment("Testing");
        http.HttpContext!.Response.Cookies.Append(AuthCookie.Name, token, AuthCookie.Options(secure, expiresAt));

        // No email, password or token is logged (SRS-096). No token in the body (ADR 0023).
        return Results.Ok(new LoginResponse(employee.Id, employee.Name, employee.Role));
    }
}
