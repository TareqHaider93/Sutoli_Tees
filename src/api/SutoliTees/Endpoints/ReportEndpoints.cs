using Microsoft.AspNetCore.Mvc;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Reports;

namespace SutoliTees.Endpoints;

public static class ReportEndpoints
{
    public static IServiceCollection AddReportEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<LeadReportReader>()
            .AddScoped<CallerResolver>();

    public static void MapReportEndpoints(this WebApplication app)
    {
        app.MapGet("/reports/leads", GetLeadReportAsync)
            .RequireAuthorization(RoutePolicies.OwnerManager)
            .WithTags("Reports")
            .WithName("GetLeadReport")
            .WithSummary("Lead counts per salesperson for a Dhaka month, and the month's first-contact speeds.")
            .Produces<LeadReportResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    private static async Task<IResult> GetLeadReportAsync(
        [FromQuery] string? month,
        CallerResolver callers,
        LeadReportReader reader,
        IClock clock,
        CompanyTimeZone zone,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(cancellationToken);

        // One "now" for the whole request: the default month and the window read one instant.
        var now = clock.UtcNow;
        var todayDhaka = zone.CompanyDate(now);
        var parsed = MonthParser.Parse(month, todayDhaka);
        var window = MonthParser.Window(parsed, zone);

        return Results.Ok(await reader.ReadAsync(caller, window, cancellationToken));
    }
}
