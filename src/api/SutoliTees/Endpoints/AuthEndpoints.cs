using Microsoft.AspNetCore.Identity;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Endpoints;

/// <summary>
/// The sign-in route, <c>POST /auth/login</c> (ADR 0023, GR-089). Infrastructure like
/// <c>/health</c>: anonymous, and it sets the JWT in the HttpOnly cookie. There is no logout
/// route — the server treats an absent cookie as no credential (ADR 0023).
/// </summary>
public static class AuthEndpoints
{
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
