using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Command.Publish;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Events;

public sealed class PublishEventTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Publishes_draft_event_with_price()
    {
        var eventId = await SeedDraftAsync();
        await SetPriceAsync(eventId, "VIP", 100m);
        await using var db = fixture.CreateDbContext();

        var result = await new PublishEventCommandHandler(db, new PublishEventCommandValidator()).Handle(
            new PublishEventCommand(eventId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(EventStatus.OnSale, (await verifyDb.Events.SingleAsync(e => e.Id == eventId)).Status);
    }

    [Fact]
    public async Task Fails_when_event_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new PublishEventCommandHandler(db, new PublishEventCommandValidator()).Handle(
            new PublishEventCommand(Guid.NewGuid()), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_event_has_no_prices()
    {
        var eventId = await SeedDraftAsync();
        await AssertPublishFailureAsync(eventId, EventErrors.InvalidPriceList, EventStatus.Draft);
    }

    [Fact]
    public async Task Fails_when_event_is_not_draft()
    {
        var eventId = await SeedDraftAsync();
        await SetPriceAsync(eventId, "VIP", 100m);
        await using (var db = fixture.CreateDbContext())
        {
            var eventEntity = await db.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
            Assert.True(eventEntity.Publish(DateTime.UtcNow).IsSuccess);
            await db.SaveChangesAsync();
        }
        await AssertPublishFailureAsync(eventId, EventErrors.StatusMustBeDraft, EventStatus.OnSale);
    }

    [Fact]
    public async Task Fails_when_start_date_has_passed()
    {
        var eventId = await SeedDraftAsync();
        await SetPriceAsync(eventId, "VIP", 100m);
        await using (var db = fixture.CreateDbContext())
        {
            var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
            db.Entry(eventEntity).Property("StartsAtUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }
        await AssertPublishFailureAsync(eventId, EventErrors.InvalidStartDate, EventStatus.Draft);
    }

    [Fact]
    public async Task Validation_rejects_empty_event_id()
    {
        var validation = await new PublishEventCommandValidator().ValidateAsync(new PublishEventCommand(Guid.Empty));
        Assert.False(validation.IsValid);
    }

    private async Task AssertPublishFailureAsync(Guid eventId, SharedKernel.Errors.Error expected, EventStatus status)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new PublishEventCommandHandler(db, new PublishEventCommandValidator()).Handle(
            new PublishEventCommand(eventId), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal(expected.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(status, (await verifyDb.Events.SingleAsync(e => e.Id == eventId)).Status);
    }

    private async Task SetPriceAsync(Guid eventId, string section, decimal amount)
    {
        await using var db = fixture.CreateDbContext();
        var eventEntity = await db.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
        Assert.True(eventEntity.SetPrice(section, new Money(amount, "EGP")).IsSuccess);
        await db.SaveChangesAsync();
    }

    private async Task<Guid> SeedDraftAsync()
    {
        var venueId = await SeedVenueAsync();
        var eventResult = Event.Create("Concert", "Live", venueId, DateTime.UtcNow.AddDays(7), DateTime.UtcNow);
        Assert.True(eventResult.IsSuccess);
        await using var db = fixture.CreateDbContext();
        db.Events.Add(eventResult.Value);
        await db.SaveChangesAsync();
        return eventResult.Value.Id;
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
