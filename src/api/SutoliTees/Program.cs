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
using SutoliTees.Endpoints;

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
        // The password policy is GR-010 and is not ruled. These are ASP.NET Core Identity's own
        // defaults plus a length floor, kept here so the connecting commit does not have to
        // invent them; a human ruling replaces them.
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

// ---- Sign-in: SET UP BUT NOT CONNECTED ---------------------------------------
//
// The scheme, the token service and the packages are registered so the connecting commit is a
// wiring change. What is deliberately absent is `app.UseAuthentication()`,
// `app.UseAuthorization()`, `.RequireAuthorization()` on any route, and the sign-in endpoint.
//
// Every route is open and answers without a token. Do not read a caller identity from a token
// claim — take it from an explicit parameter and say so in a comment, because the parameter is
// replaced by a claim when sign-in connects.
//
// See docs/adr/0011-auth-deferred.md.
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
    });

builder.Services.AddAuthorization();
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
        Description = "Sign-in is not connected yet — see docs/adr/0011-auth-deferred.md. Every route answers without a token.",
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "bearer" },
        }] = Array.Empty<string>(),
    });
});

builder.Services.AddScoped<Seeder>();
builder.Services.AddLeadEndpoints();
builder.Services.AddLeaveRequestEndpoints();
builder.Services.AddAttendanceEndpoints();
builder.Services.AddRosterEndpoints();

// ---- Pipeline ---------------------------------------------------------------

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(ApiStatusCodeHandler.WriteAsync);

if (app.Environment.IsDevelopment() || builder.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// NOT called: app.UseAuthentication(); app.UseAuthorization();
// See the sign-in block above and docs/adr/0011-auth-deferred.md.

app.MapHealthEndpoints();
app.MapLeadEndpoints();
app.MapLeaveRequestEndpoints();
app.MapAttendanceEndpoints();
app.MapRosterEndpoints();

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
