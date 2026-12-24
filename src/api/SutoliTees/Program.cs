using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SutoliTees;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Assignment;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;
using SutoliTees.Endpoints;
using SutoliTees.Jobs;

// The `openapi` argument writes the committed document and exits without serving. The flag is
// read here, but the writer runs after the services are registered, because the document is
// generated from the running application and cannot describe an endpoint that does not exist.
var writeOpenApiDocument = args.Contains("openapi", StringComparer.OrdinalIgnoreCase);

var builder = WebApplication.CreateBuilder(args);

// ---- Configuration -----------------------------------------------------------

var jwtOptions = new JwtOptions();
builder.Configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);

if (string.IsNullOrWhiteSpace(jwtOptions.Key))
{
    // A fresh clone must run with no setup, so a development key is generated when none is
    // configured. It changes on every restart, which makes it useless to an attacker and
    // useless across restarts — exactly right for a development default.
    jwtOptions.Key = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Convert.ToBase64String(Guid.NewGuid().ToByteArray());
}

jwtOptions.Validate();

builder.Services.AddSingleton(jwtOptions);
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

var companyTimeZone = new CompanyTimeZone(builder.Configuration["App:TimeZoneId"]);
builder.Services.AddSingleton(companyTimeZone);

// ---- Services ---------------------------------------------------------------

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddHttpContextAccessor();

// The provider is chosen here rather than in the test project, so the test project swaps one
// registration instead of fighting a second one. EF Core allows one provider per service
// provider, and registering both fails at the first query.
//
// The API tests that prove the assignment lock need real SQL Server — SQLite serialises
// writes, so on SQLite those tests pass even with no lock at all. See
// docs/adr/0010-serializable-assignment-lock.md.
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<SutoliTeesDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("Sutoli")));
}
else
{
    builder.Services.AddDbContext<SutoliTeesDbContext>();
}

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        // ADR 0014 ratifies this password policy and the failed-attempt count; it is no longer
        // GR-010 waiting on a ruling. The lockout duration and the hashing algorithm's name are
        // still PENDING GR-010 (ADR 0014, "Left open"), so Identity's own defaults apply there.
        options.Password.RequiredLength = 10;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<SutoliTeesDbContext>()
    .AddDefaultTokenProviders();

// ---- Sign-in: CONNECTED (ADR 0014, ADR 0023) ----------------------------------
//
// The JWT bearer scheme reads the token from the HttpOnly, SameSite=Strict cookie set by
// POST /auth/login (ADR 0023); no Authorization header path is added. The pipeline calls
// UseAuthentication and UseAuthorization, and every business route carries its ADR 0013 policy
// (Endpoints/RoutePolicies.cs). /health and /auth/login are the only anonymous routes.
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // The token's claim names are the ones the role is read from, so the handler's default
        // claim mapping is turned off — otherwise "role" would be rewritten to a schema URI
        // and the role lookup would find nothing.
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = TokenClaims.Role,
            NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier,
        };

        // ADR 0023 (GR-090): the token rides in the HttpOnly cookie, not an Authorization header.
        // An absent cookie is no credential, so the handler leaves the request anonymous.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue(AuthCookie.Name, out var token)
                    && !string.IsNullOrWhiteSpace(token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddRoutePolicies();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.Configure<ApiBehaviorOptions>(ApiBehaviorOptionsSetup.UseApiErrorContract);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sutoli Tees API",
        Version = "v1",
        Description = "The HR and CRM system for Sutoli Tees: customers, leads, employees, shifts, roster, leave, attendance, reports and targets.",
    });

    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "The JWT rides in the HttpOnly cookie set by POST /auth/login (ADR 0023); this header is not read.",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "bearer" },
        }] = Array.Empty<string>(),
    });
});

// ---- Bolt 004: assignment engine, notices and the per-minute job ---------------
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<RosterEntryRepository>();
builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<LeaveRequestRepository>();
builder.Services.AddScoped<ShiftRepository>();
builder.Services.AddScoped<AtWorkRule>();
builder.Services.AddScoped<EligibilityQuery>();
builder.Services.AddScoped<Ranking>();
builder.Services.AddScoped<NoticeWriter>();
builder.Services.AddScoped<ILeadAssignmentService, AssignmentService>();
builder.Services.AddScoped<LeadDeadlineDuties>();

// The per-minute job is registered outside the Testing environment only: the tests call
// LeadDeadlineDuties directly with a pinned clock (ADR 0002).
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddHostedService<LeadDeadlineJob>();
}

builder.Services.AddScoped<Seeder>();
builder.Services.AddAuthEndpoints();
builder.Services.AddLeadEndpoints();
builder.Services.AddLeaveRequestEndpoints();
builder.Services.AddAttendanceEndpoints();
builder.Services.AddRosterEndpoints();
builder.Services.AddReportEndpoints();
builder.Services.AddTargetEndpoints();

// ---- Pipeline ---------------------------------------------------------------

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(ApiStatusCodeHandler.WriteAsync);

if (app.Environment.IsDevelopment() || builder.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ADR 0014, ADR 0023: authentication (reads the cookie) then authorization (each route's
// ADR 0013 policy), before the endpoints.
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapAuthEndpoints();
app.MapLeadEndpoints();
app.MapLeaveRequestEndpoints();
app.MapAttendanceEndpoints();
app.MapRosterEndpoints();
app.MapReportEndpoints();
app.MapTargetEndpoints();

// The document is written from the built application, so the routes above are the routes the
// document describes. Nothing is seeded and no database is touched: the document is about the
// shape of the API, not about its data.
if (writeOpenApiDocument)
{
    await OpenApiWriter.WriteAsync(app);
    return;
}

await MigrateAndSeedAsync(app);

app.Run();

static async Task MigrateAndSeedAsync(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("SutoliTees.Startup");

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

    if (!app.Environment.IsEnvironment("Testing"))
    {
        await db.Database.MigrateAsync();
    }

    if (app.Configuration.GetValue("Seed:Enabled", app.Environment.IsDevelopment()))
    {
        var seeder = scope.ServiceProvider.GetRequiredService<Seeder>();
        await seeder.SeedAsync();
        logger.LogInformation("The development seed is applied.");
    }
}

/// <summary>Exposed so the API test project can use <c>WebApplicationFactory</c>.</summary>
public partial class Program;
