using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /roster-entries</c> through the real application on SQLite. Both refusals are
/// business rules, and the check constraint and the two queries behind them are portable, so
/// SQLite hides neither.
/// </summary>
public sealed class TheRosterRefusesAnImpossibleEntryTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private static readonly DateOnly Wednesday = new(2027, 1, 13);

    private readonly HttpClient _client = factory.CreateClient();

    // AC13.3
    [Fact]
    public async Task a_person_on_approved_leave_that_day_is_refused_with_409_and_nothing_is_stored()
    {
        var (person, morning, evening) = await SeedAsync();
        await SeedLeaveAsync(person, LeaveStatus.Approved);

        var response = await AddEntryAsync(person, morning, Wednesday);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await EntriesForAsync(person, Wednesday)).Should().BeEmpty();
    }

    // AC13.4
    [Fact]
    public async Task a_person_with_pending_leave_that_day_is_accepted()
    {
        var (person, morning, _) = await SeedAsync();
        await SeedLeaveAsync(person, LeaveStatus.Pending);

        var response = await AddEntryAsync(person, morning, Wednesday);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // AC14.1
    [Fact]
    public async Task the_same_person_in_both_shifts_on_one_date_is_refused_with_422()
    {
        var (person, morning, evening) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);

        var response = await AddEntryAsync(person, evening, Wednesday);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    // AC14.2
    [Fact]
    public async Task a_refused_second_shift_leaves_the_first_entry_unchanged()
    {
        var (person, morning, evening) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);

        await AddEntryAsync(person, evening, Wednesday);

        var entries = await EntriesForAsync(person, Wednesday);
        entries.Should().ContainSingle().Which.ShiftId.Should().Be(morning.Id);
    }

    // AC14.3
    [Fact]
    public async Task the_same_person_on_a_different_day_is_accepted()
    {
        var (person, morning, _) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);

        var response = await AddEntryAsync(person, morning, Wednesday.AddDays(1));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // AC13.5
    [Fact]
    public async Task a_refusal_names_the_field_and_writes_no_partial_entry()
    {
        var (person, _, evening) = await SeedAsync();
        await SeedLeaveAsync(person, LeaveStatus.Approved);

        var response = await AddEntryAsync(person, evening, Wednesday);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("employeeId");
        (await EntriesForAsync(person, Wednesday)).Should().BeEmpty();
    }

    // AC13.1
    [Fact]
    public async Task the_week_read_returns_exactly_the_two_shifts()
    {
        await SeedAsync();

        var week = await _client.GetFromJsonAsync<RosterWeekResponse>("/roster?week=2027-01-13");

        week!.Shifts.Select(s => s.Name).Should().BeEquivalentTo(["10:00-16:00", "16:00-22:00"]);
    }

    // AC13.2 — the week read states who works which day and which shift, and GR-079 pages it.
    [Fact]
    public async Task the_week_read_states_who_works_which_day_and_which_shift()
    {
        var (person, morning, _) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);

        var week = await _client.GetFromJsonAsync<RosterWeekResponse>("/roster?week=2027-01-13");

        // The fixture is shared by the whole class, so only this person's entry is asserted.
        week!.Entries.Items.Should().ContainSingle(e => e.EmployeeId == person.Id).Which.Should().BeEquivalentTo(new
        {
            EmployeeId = person.Id,
            ShiftId = morning.Id,
            Weekday = DayOfWeek.Wednesday,
            Date = Wednesday,
        });

        // The entry belongs to the week that starts on 2027-01-10, so the next week does not hold it.
        var nextWeek = await _client.GetFromJsonAsync<RosterWeekResponse>("/roster?week=2027-01-20");
        nextWeek!.Entries.Items.Should().NotContain(e => e.EmployeeId == person.Id);
    }

    // GR-052 — a second identical roster entry answers 422, and the first is untouched.
    [Fact]
    public async Task a_second_identical_entry_is_refused_with_422()
    {
        var (person, morning, _) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);

        var response = await AddEntryAsync(person, morning, Wednesday);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await EntriesForAsync(person, Wednesday)).Should().ContainSingle();
    }

    // AC10.5 — approved leave makes the person absent on the days it covers, and on no other day.
    [Fact]
    public async Task an_entry_on_a_day_the_approved_leave_does_not_cover_is_accepted()
    {
        var (person, morning, _) = await SeedAsync();
        await SeedLeaveAsync(person, LeaveStatus.Approved);

        var response = await AddEntryAsync(person, morning, Wednesday.AddDays(1));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // AC11.4 and AC11.5 — only approved leave makes a person absent, so a refused or a cancelled
    // request covering the day does not refuse the entry.
    [Theory]
    [InlineData(LeaveStatus.Refused)]
    [InlineData(LeaveStatus.Cancelled)]
    public async Task a_leave_state_other_than_approved_does_not_make_the_person_absent(string status)
    {
        var (person, morning, _) = await SeedAsync();
        await SeedLeaveAsync(person, status);

        var response = await AddEntryAsync(person, morning, Wednesday);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // AC13.6 — GR-020: every employee reads the whole roster, so an operator sees another
    // person's entry.
    [Fact]
    public async Task an_operator_reads_the_whole_roster()
    {
        var (person, morning, _) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);
        var reader = await SeedEmployeeAsync(Roles.Operator);

        var week = await ReadWeekAsAsync(reader, "/roster?week=2027-01-13&size=100");

        week.Entries.Items.Should().Contain(e => e.EmployeeId == person.Id);
    }

    // GR-030 — week=YYYY-MM-DD, so another format is invalid input and the answer names the field.
    [Fact]
    public async Task a_week_written_in_another_format_answers_422_naming_the_week_field()
    {
        var response = await _client.GetAsync("/roster?week=2027-01");

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("week");
    }

    // GR-030 — an omitted week is the current Dhaka week. Pinned at 20:00 UTC on Saturday the
    // 16th, which is already Sunday the 17th in Dhaka, so the week that starts on the 17th is read.
    [Fact]
    public async Task a_missing_week_reads_the_current_dhaka_week()
    {
        var pinned = new DateTimeOffset(2027, 1, 16, 20, 0, 0, TimeSpan.Zero);
        using var pinnedApp = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<IClock>(new PinnedClock(pinned))));

        var week = await pinnedApp.CreateClient().GetFromJsonAsync<RosterWeekResponse>("/roster");

        week!.WeekStart.Should().Be(new DateOnly(2027, 1, 17));
    }

    // GR-079 — the week read is paged, so a page of one holds one entry while the week holds more.
    [Fact]
    public async Task the_week_read_returns_one_page_of_entries()
    {
        var (person, morning, _) = await SeedAsync();
        await AddEntryAsync(person, morning, Wednesday);
        await AddEntryAsync(person, morning, Wednesday.AddDays(1));

        var week = await _client.GetFromJsonAsync<RosterWeekResponse>("/roster?week=2027-01-13&size=1");

        week!.Entries.Size.Should().Be(1);
        week.Entries.Items.Should().ContainSingle();
        (await EntriesForAsync(person, Wednesday)).Should().ContainSingle();
        (await EntriesForAsync(person, Wednesday.AddDays(1))).Should().ContainSingle();
    }

    // §Build item 8 — an employee that does not exist is invalid input, so the answer names the
    // field instead of failing the foreign key.
    [Fact]
    public async Task an_entry_for_an_employee_that_does_not_exist_answers_422_naming_the_field()
    {
        var (_, morning, _) = await SeedAsync();

        var response = await _client.PostAsJsonAsync(
            "/roster-entries",
            new CreateRosterEntryRequest(Guid.NewGuid(), morning.Id, Wednesday));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("employeeId");
    }

    // GR-028 — the roster covers Sunday to Thursday, so a Friday or a Saturday is not a roster
    // day. The date field is invalid input and §Build item 8's 422 naming the field applies.
    [Theory]
    [InlineData("2027-01-15")] // Friday
    [InlineData("2027-01-16")] // Saturday
    public async Task an_entry_on_a_weekend_day_is_refused_with_422_naming_the_date_field(string date)
    {
        var (person, morning, _) = await SeedAsync();
        var weekendDay = DateOnly.Parse(date);

        var response = await AddEntryAsync(person, morning, weekendDay);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("date");
        (await EntriesForAsync(person, weekendDay)).Should().BeEmpty();
    }

    // §Build item 8 — every input is validated on the server and the answer names the bad field.
    // Without the check the request reaches the database and the foreign key fails, which is a
    // crash rather than a 422.
    [Fact]
    public async Task an_entry_without_an_employee_answers_422_naming_the_employee_field()
    {
        var (_, morning, _) = await SeedAsync();

        var response = await _client.PostAsJsonAsync(
            "/roster-entries",
            new CreateRosterEntryRequest(Guid.Empty, morning.Id, Wednesday));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("employeeId");
    }

    [Fact]
    public async Task an_entry_without_a_shift_answers_422_naming_the_shift_field()
    {
        var (person, _, _) = await SeedAsync();

        var response = await _client.PostAsJsonAsync(
            "/roster-entries",
            new CreateRosterEntryRequest(person.Id, Guid.Empty, Wednesday));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("shiftId");
    }

    [Fact]
    public async Task an_entry_for_a_shift_that_does_not_exist_answers_422_naming_the_shift_field()
    {
        var (person, _, _) = await SeedAsync();

        var response = await _client.PostAsJsonAsync(
            "/roster-entries",
            new CreateRosterEntryRequest(person.Id, Guid.NewGuid(), Wednesday));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("shiftId");
    }

    [Fact]
    public async Task an_entry_without_a_date_answers_422_naming_the_date_field()
    {
        var (person, morning, _) = await SeedAsync();

        var response = await _client.PostAsJsonAsync(
            "/roster-entries",
            new CreateRosterEntryRequest(person.Id, morning.Id, null));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("date");
    }

    private Task<HttpResponseMessage> AddEntryAsync(Employee person, Shift shift, DateOnly date) =>
        _client.PostAsJsonAsync("/roster-entries", new CreateRosterEntryRequest(person.Id, shift.Id, date));

    // The two shifts are the system's own, so every test in this class reads the same pair
    // rather than adding another. AC13.1 asserts there are exactly two.
    private async Task<(Employee Person, Shift Morning, Shift Evening)> SeedAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var person = Employee.Create("Roster Person", Roles.Salesperson, isSenior: false, login: $"roster-{Guid.NewGuid():N}");
        db.Employees.Add(person);

        var morning = await FindOrAddShiftAsync(db, "10:00-16:00", new TimeOnly(10, 0), new TimeOnly(16, 0));
        var evening = await FindOrAddShiftAsync(db, "16:00-22:00", new TimeOnly(16, 0), new TimeOnly(22, 0));

        await db.SaveChangesAsync();
        return (person, morning, evening);
    }

    private static async Task<Shift> FindOrAddShiftAsync(SutoliTeesDbContext db, string name, TimeOnly start, TimeOnly end)
    {
        var existing = await db.Shifts.SingleOrDefaultAsync(s => s.Name == name);
        if (existing is not null)
        {
            return existing;
        }

        var shift = Shift.Create(name, start, end);
        db.Shifts.Add(shift);
        return shift;
    }

    private async Task SeedLeaveAsync(Employee person, string status)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var leave = LeaveRequest.Create(person.Id, Wednesday, Wednesday);
        db.LeaveRequests.Add(leave);

        if (status == LeaveStatus.Approved)
        {
            leave.Approve();
        }
        else if (status != LeaveStatus.Pending)
        {
            // No endpoint writes `refused` or `cancelled` yet — the scope guard refuses both routes —
            // so the state is stored here to prove the rule that only approved leave counts.
            db.Entry(leave).Property(r => r.Status).CurrentValue = status;
        }

        await db.SaveChangesAsync();
    }

    private async Task<IReadOnlyList<RosterEntry>> EntriesForAsync(Employee person, DateOnly date)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var roster = scope.ServiceProvider.GetRequiredService<RosterRepository>();
        return await roster.ListForEmployeeOnDateAsync(person.Id, date);
    }

    private async Task<Employee> SeedEmployeeAsync(string role)
    {
        var employee = Employee.Create("Roster Reader", role, isSenior: false, login: $"roster-{Guid.NewGuid():N}");

        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);
        return employee;
    }

    private async Task<RosterWeekResponse> ReadWeekAsAsync(Employee caller, string path)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(CallerResolver.Header, caller.Id.ToString());

        var response = await _client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<RosterWeekResponse>())!;
    }

    private sealed class PinnedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset UtcNow { get; } = now;
    }
}
