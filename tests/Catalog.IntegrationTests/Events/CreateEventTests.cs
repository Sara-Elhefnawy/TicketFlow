/*
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Command.Create;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Events;

public sealed class CreateEventTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Creates_draft_event_for_existing_venue()
    {
        var venueId = await SeedVenueAsync();
        var startsAt = DateTime.UtcNow.AddDays(7);
        await using var db = fixture.CreateDbContext();

        var result = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand("Concert", "Live show", venueId, startsAt), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Events.SingleAsync(e => e.Id == result.Value);
        Assert.Equal(EventStatus.Draft, saved.Status);
        Assert.Equal(venueId, saved.VenueId);
    }

    [Fact]
    public async Task Fails_when_venue_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var before = await db.Events.CountAsync();
        var result = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand("Concert", "Live show", Guid.NewGuid(), DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(VenueErrors.NotFound.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Events.CountAsync());
    }

    [Fact]
    public async Task Fails_when_start_date_is_not_in_future()
    {
        var venueId = await SeedVenueAsync();
        await using var db = fixture.CreateDbContext();
        var before = await db.Events.CountAsync();
        var result = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand("Concert", "Live show", venueId, DateTime.UtcNow.AddMinutes(-1)),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidStartDate.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Events.CountAsync());
    }

    [Theory]
    [InlineData("", "Live show")]
    [InlineData("Concert", "")]
    [InlineData(" ", "Live show")]
    [InlineData("Concert", " ")]
    public async Task Fails_when_title_or_description_is_blank(string title, string description)
    {
        var venueId = await SeedVenueAsync();
        await using var db = fixture.CreateDbContext();
        var before = await db.Events.CountAsync();

        var result = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand(title, description, venueId, DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Events.CountAsync());
    }

    [Fact]
    public async Task Fails_when_title_or_description_is_overlength()
    {
        var venueId = await SeedVenueAsync();
        await using var db = fixture.CreateDbContext();
        var before = await db.Events.CountAsync();

        var titleResult = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand(new string('T', 101), "Live show", venueId, DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);
        Assert.True(titleResult.IsFailure);
        Assert.Equal(before, await db.Events.CountAsync());

        var descriptionResult = await new CreateEventCommandHandler(db, new CreateEventCommandValidator()).Handle(
            new CreateEventCommand("Concert", new string('D', 256), venueId, DateTime.UtcNow.AddDays(1)),
            CancellationToken.None);
        Assert.True(descriptionResult.IsFailure);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Events.CountAsync());
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public async Task Validation_rejects_empty_fields_or_past_start(bool emptyVenue, bool emptyTitle, bool pastStart)
    {
        var startsAt = pastStart ? DateTime.UtcNow.AddMinutes(-1) : DateTime.UtcNow.AddDays(1);
        var validation = await new CreateEventCommandValidator().ValidateAsync(
            new CreateEventCommand(emptyTitle ? "" : "Concert", "Live show",
                emptyVenue ? Guid.Empty : Guid.NewGuid(), startsAt));

        Assert.False(validation.IsValid);
    }

    [Fact]
    public async Task Validation_rejects_overlength_fields()
    {
        var validation = await new CreateEventCommandValidator().ValidateAsync(
            new CreateEventCommand(new string('T', 101), new string('D', 256),
                Guid.NewGuid(), DateTime.UtcNow.AddDays(1)));

        Assert.False(validation.IsValid);
    }

    private async Task<Guid> SeedVenueAsync()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CreateVenueCommandHandler(db, new CreateVenueCommandValidator()).Handle(
            new CreateVenueCommand("Arena", "Cairo", "Street"), CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
*/
