using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// Eligibility, the seniority gate and the ranking (AC15–AC17) through <c>POST /leads</c> on
/// SQLite. Each test has its own Dhaka day and its own salespeople, so the shared class database
/// never makes one test's eligible salesperson a candidate in another.
/// </summary>
public sealed class AssigningANewLeadTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);
    private static readonly DateOnly Deadline = new(2027, 3, 1);

    // AC15.2 — checked in but not rostered for the running shift: not eligible, the lead waits.
    [Fact]
    public async Task a_salesperson_not_rostered_for_the_running_shift_is_not_eligible()
    {
        var (owner, now) = await ArrangeDayAsync(new DateOnly(2027, 1, 3));
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.CheckInAsync(factory, karim.Id, now);

        var lead = await CreateLeadAsync(owner, "Not Rostered Co", 20);

        lead.OwnerName.Should().BeNull();
    }

    // AC15.3 — rostered but not checked in: not eligible.
    [Fact]
    public async Task a_salesperson_rostered_but_not_checked_in_is_not_eligible()
    {
        var (owner, _) = await ArrangeDayAsync(new DateOnly(2027, 1, 4));
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.RosterAsync(factory, karim.Id, new DateOnly(2027, 1, 4));

        var lead = await CreateLeadAsync(owner, "Not Checked In Co", 20);

        lead.OwnerName.Should().BeNull();
    }

    // AC15.4 — rostered and checked in, but approved leave covers today: not eligible.
    [Fact]
    public async Task a_salesperson_on_approved_leave_is_not_eligible()
    {
        var day = new DateOnly(2027, 1, 5);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        await ApiTestOffice.SeedLeaveAsync(factory, karim.Id, day, day, approve: true);

        var lead = await CreateLeadAsync(owner, "Approved Leave Co", 20);

        lead.OwnerName.Should().BeNull();
    }

    // AC15.5 — checked out mid-shift: away, not eligible.
    [Fact]
    public async Task a_salesperson_checked_out_mid_shift_is_not_eligible()
    {
        var day = new DateOnly(2027, 1, 6);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        await ApiTestOffice.CheckOutAsync(factory, karim.Id, now.AddMinutes(10));

        var lead = await CreateLeadAsync(owner, "Checked Out Co", 20);

        lead.OwnerName.Should().BeNull();
    }

    // AC15.6 — pending leave never disqualifies (only approved does).
    [Fact]
    public async Task a_salesperson_with_pending_leave_remains_eligible()
    {
        var day = new DateOnly(2027, 1, 7);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        await ApiTestOffice.SeedLeaveAsync(factory, karim.Id, day, day, approve: false);

        var lead = await CreateLeadAsync(owner, "Pending Leave Co", 20);

        lead.OwnerName.Should().Be("Karim");
    }

    // AC15.6 — refused leave never disqualifies.
    [Fact]
    public async Task a_salesperson_with_refused_leave_remains_eligible()
    {
        var day = new DateOnly(2027, 1, 10);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        var leave = await ApiTestOffice.SeedLeaveAsync(factory, karim.Id, day, day, approve: false);
        await ApiTestOffice.SetLeaveStatusAsync(factory, leave.Id, LeaveStatus.Refused);

        var lead = await CreateLeadAsync(owner, "Refused Leave Co", 20);

        lead.OwnerName.Should().Be("Karim");
    }

    // AC15.6 — cancelled leave never disqualifies.
    [Fact]
    public async Task a_salesperson_with_cancelled_leave_remains_eligible()
    {
        var day = new DateOnly(2027, 1, 11);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        var leave = await ApiTestOffice.SeedLeaveAsync(factory, karim.Id, day, day, approve: false);
        await ApiTestOffice.SetLeaveStatusAsync(factory, leave.Id, LeaveStatus.Cancelled);

        var lead = await CreateLeadAsync(owner, "Cancelled Leave Co", 20);

        lead.OwnerName.Should().Be("Karim");
    }

    // AC15.1 — an operator at work is never a candidate: only salespeople are eligible.
    [Fact]
    public async Task an_operator_at_work_is_never_eligible()
    {
        var day = new DateOnly(2027, 1, 12);
        var (owner, now) = await ArrangeDayAsync(day);
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "Rahim", Roles.Operator);
        await ApiTestOffice.PlaceAtWorkAsync(factory, operatorEmployee.Id, day, now);

        var lead = await CreateLeadAsync(owner, "Operator Only Co", 20);

        lead.OwnerName.Should().BeNull();
    }

    // AC16.1, AC16.5 — 100 pieces or more goes to the senior salesperson even when a junior is eligible.
    [Fact]
    public async Task a_hundred_pieces_goes_to_the_senior_salesperson_when_one_is_eligible()
    {
        var day = new DateOnly(2027, 1, 13);
        var (owner, now) = await ArrangeDayAsync(day);
        var senior = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var junior = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: false);
        await ApiTestOffice.PlaceAtWorkAsync(factory, senior.Id, day, now);
        await ApiTestOffice.PlaceAtWorkAsync(factory, junior.Id, day, now);
        // The junior is the freshest (fewest open leads); the gate must still pick the senior.
        await ApiTestOffice.SeedLeadAsync(factory, "Senior Busy Co", senior.Id, 10, Deadline, now);
        await ApiTestOffice.SeedLeadAsync(factory, "Senior Busy Co 2", senior.Id, 10, Deadline, now);

        var lead = await CreateLeadAsync(owner, "Hundred Senior Co", 100);

        lead.OwnerName.Should().Be("Karim");
    }

    // AC16.2, AC16.4 — 100 pieces with only a junior eligible: the lead waits, never to the junior.
    [Fact]
    public async Task a_hundred_pieces_waits_when_only_a_junior_is_eligible()
    {
        var day = new DateOnly(2027, 1, 14);
        var (owner, now) = await ArrangeDayAsync(day);
        var junior = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: false);
        await ApiTestOffice.PlaceAtWorkAsync(factory, junior.Id, day, now);

        var lead = await CreateLeadAsync(owner, "Hundred Junior Co", 100);

        lead.OwnerName.Should().BeNull();
        lead.Owners.Should().BeEmpty();
    }

    // AC16.3 — 99 pieces is below the gate: the junior receives it.
    [Fact]
    public async Task ninety_nine_pieces_may_go_to_a_junior()
    {
        var day = new DateOnly(2027, 1, 17);
        var (owner, now) = await ArrangeDayAsync(day);
        var junior = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: false);
        await ApiTestOffice.PlaceAtWorkAsync(factory, junior.Id, day, now);

        var lead = await CreateLeadAsync(owner, "Ninety Nine Co", 99);

        lead.OwnerName.Should().Be("Nabila");
    }

    // AC17.1 — the eligible salesperson with fewer open leads wins.
    [Fact]
    public async Task the_salesperson_with_fewer_open_leads_wins()
    {
        var day = new DateOnly(2027, 1, 18);
        var (owner, now) = await ArrangeDayAsync(day);
        var busy = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var free = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, busy.Id, day, now);
        await ApiTestOffice.PlaceAtWorkAsync(factory, free.Id, day, now);
        await ApiTestOffice.SeedLeadAsync(factory, "Busy One Co", busy.Id, 10, Deadline, now);
        await ApiTestOffice.SeedLeadAsync(factory, "Busy Two Co", busy.Id, 10, Deadline, now);
        await ApiTestOffice.SeedLeadAsync(factory, "Free One Co", free.Id, 10, Deadline, now);

        var lead = await CreateLeadAsync(owner, "Fewest Open Co", 20);

        lead.OwnerName.Should().Be("Nabila");
    }

    // AC17.2 — same open count: the one whose last lead is oldest (waited longest) wins.
    [Fact]
    public async Task with_equal_open_counts_the_salesperson_waiting_longest_wins()
    {
        var day = new DateOnly(2027, 1, 19);
        var (owner, now) = await ArrangeDayAsync(day);
        var waited = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var recent = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, waited.Id, day, now);
        await ApiTestOffice.PlaceAtWorkAsync(factory, recent.Id, day, now);
        await ApiTestOffice.SeedLeadAsync(factory, "Waited Long Co", waited.Id, 10, Deadline, now.AddHours(-4));
        await ApiTestOffice.SeedLeadAsync(factory, "Received Recent Co", recent.Id, 10, Deadline, now.AddHours(-1));

        var lead = await CreateLeadAsync(owner, "Longest Wait Co", 20);

        lead.OwnerName.Should().Be("Karim");
    }

    // AC17.6 — a salesperson who never held a lead ranks before one who has, even when the
    // earlier lead is closed and the open counts are equal.
    [Fact]
    public async Task a_salesperson_who_never_held_a_lead_ranks_first_on_a_tie()
    {
        var day = new DateOnly(2027, 1, 20);
        var (owner, now) = await ArrangeDayAsync(day);
        var held = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var neverHeld = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, held.Id, day, now);
        await ApiTestOffice.PlaceAtWorkAsync(factory, neverHeld.Id, day, now);
        var lost = await ApiTestOffice.SeedLeadAsync(factory, "Closed Earlier Co", held.Id, 10, Deadline, now.AddHours(-3));
        await ApiTestOffice.WalkLeadToAsync(factory, lost, Stages.Lost, now.AddHours(-2));

        var lead = await CreateLeadAsync(owner, "Never Held Co", 20);

        lead.OwnerName.Should().Be("Nabila");
    }

    // AC17.4 — once a salesperson receives a lead, the next lead sees the updated count:
    // after the never-held Nabila takes the first lead, the zero-open Karim takes the second.
    [Fact]
    public async Task a_new_lead_counts_in_its_new_owners_open_total_for_the_next_assignment()
    {
        var day = new DateOnly(2027, 1, 21);
        var (owner, now) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, now);
        await ApiTestOffice.PlaceAtWorkAsync(factory, nabila.Id, day, now);
        var old = await ApiTestOffice.SeedLeadAsync(factory, "Counted Earlier Co", karim.Id, 10, Deadline, now.AddHours(-2));
        await ApiTestOffice.WalkLeadToAsync(factory, old, Stages.Lost, now.AddHours(-1));

        var first = await CreateLeadAsync(owner, "Count First Co", 20);
        var second = await CreateLeadAsync(owner, "Count Second Co", 20);

        first.OwnerName.Should().Be("Nabila");
        second.OwnerName.Should().Be("Karim");
    }

    private async Task<(Employee Owner, DateTimeOffset Now)> ArrangeDayAsync(DateOnly day)
    {
        await ApiTestOffice.SeedShiftsAsync(factory);
        var now = new DateTimeOffset(day.Year, day.Month, day.Day, 5, 0, 0, TimeSpan.Zero);
        factory.Clock.Set(now);
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        return (owner, now);
    }

    private async Task<LeadResponse> CreateLeadAsync(Employee caller, string customerName, int quantity)
    {
        var response = await ApiTestOffice.PostAsync(
            _client, "/leads", caller, new CreateLeadRequest(customerName, quantity, "M, L", "white", "2027-03-01"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<LeadResponse>())!;
    }
}
