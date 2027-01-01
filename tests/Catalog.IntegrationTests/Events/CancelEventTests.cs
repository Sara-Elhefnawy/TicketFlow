using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Command.Cancel;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Events;

public sealed class CancelEventTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Cancels_draft_event()
    {
        var eventId = await SeedDraftAsync();
        await AssertCancelledAsync(eventId);
    }

    [Fact]
    public async Task Cancels_on_sale_event()
    {
        var eventId = await SeedOnSaleAsync();
        await AssertCancelledAsync(eventId);
    }

    [Fact]
    public async Task Fails_when_event_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CancelEventCommandHandler(db, new CancelEventCommandValidator()).Handle(
            new CancelEventCommand(Guid.NewGuid()), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_event_is_cancelled_already()
    {
        var eventId = await SeedDraftAsync();
        await AssertCancelledAsync(eventId);
        await AssertInvalidStatusAsync(eventId);
    }

    [Fact]
    public async Task Fails_when_event_is_finished()
    {
        var eventId = await SeedOnSaleAsync();
        await using (var db = fixture.CreateDbContext())
        {
            var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
            db.Entry(eventEntity).Property("StartsAtUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }
        await using (var db = fixture.CreateDbContext())
        {
            var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
            Assert.True(eventEntity.Finish(DateTime.UtcNow).IsSuccess);
            await db.SaveChangesAsync();
        }
        await AssertInvalidStatusAsync(eventId);
    }

    [Fact]
    public async Task Validation_rejects_empty_event_id()
    {
        var validation = await new CancelEventCommandValidator().ValidateAsync(new CancelEventCommand(Guid.Empty));
        Assert.False(validation.IsValid);
    }

    private async Task AssertCancelledAsync(Guid eventId)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CancelEventCommandHandler(db, new CancelEventCommandValidator()).Handle(
            new CancelEventCommand(eventId), CancellationToken.None);
        Assert.True(result.IsSuccess);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(EventStatus.Cancelled, (await verifyDb.Events.SingleAsync(e => e.Id == eventId)).Status);
    }

    private async Task AssertInvalidStatusAsync(Guid eventId)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CancelEventCommandHandler(db, new CancelEventCommandValidator()).Handle(
            new CancelEventCommand(eventId), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.InvalidStatus.Code, result.Error!.Code);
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

    private async Task<Guid> SeedOnSaleAsync()
    {
        var eventId = await SeedDraftAsync();
        await using var db = fixture.CreateDbContext();
        var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
        Assert.True(eventEntity.SetPrice("VIP", new Money(100m, "EGP")).IsSuccess);
        Assert.True(eventEntity.Publish(DateTime.UtcNow).IsSuccess);
        await db.SaveChangesAsync();
        return eventId;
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
