using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Command.Finish;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Events;

public sealed class FinishEventTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Finishes_on_sale_event_at_or_after_start()
    {
        var eventId = await SeedOnSaleAsync();
        await using (var db = fixture.CreateDbContext())
        {
            var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
            db.Entry(eventEntity).Property("StartsAtUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        await using var verifyDb = fixture.CreateDbContext();
        var result = await new FinishEventCommandHandler(verifyDb, new FinishEventCommandValidator()).Handle(
            new FinishEventCommand(eventId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await using var assertDb = fixture.CreateDbContext();
        Assert.Equal(EventStatus.Finished, (await assertDb.Events.SingleAsync(e => e.Id == eventId)).Status);
    }

    [Fact]
    public async Task Fails_when_event_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new FinishEventCommandHandler(db, new FinishEventCommandValidator()).Handle(
            new FinishEventCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_event_is_draft()
    {
        var eventId = await SeedDraftAsync();
        await AssertCannotFinishAsync(eventId, EventStatus.Draft);
    }

    [Fact]
    public async Task Fails_when_event_is_cancelled()
    {
        var eventId = await SeedDraftAsync();
        await CancelAsync(eventId);
        await AssertCannotFinishAsync(eventId, EventStatus.Cancelled);
    }

    [Fact]
    public async Task Fails_when_event_is_finished_already()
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
            var first = await new FinishEventCommandHandler(db, new FinishEventCommandValidator()).Handle(
                new FinishEventCommand(eventId), CancellationToken.None);
            Assert.True(first.IsSuccess);
        }
        await AssertCannotFinishAsync(eventId, EventStatus.Finished);
    }

    [Fact]
    public async Task Fails_when_on_sale_event_starts_in_the_future()
    {
        var eventId = await SeedOnSaleAsync();
        await AssertCannotFinishAsync(eventId, EventStatus.OnSale);
    }

    [Fact]
    public async Task Validation_rejects_empty_event_id()
    {
        var validation = await new FinishEventCommandValidator().ValidateAsync(new FinishEventCommand(Guid.Empty));
        Assert.False(validation.IsValid);
    }

    private async Task AssertCannotFinishAsync(Guid eventId, EventStatus status)
    {
        await using var db = fixture.CreateDbContext();
        var result = await new FinishEventCommandHandler(db, new FinishEventCommandValidator()).Handle(
            new FinishEventCommand(eventId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.CannotFinish.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(status, (await verifyDb.Events.SingleAsync(e => e.Id == eventId)).Status);
    }

    private async Task CancelAsync(Guid eventId)
    {
        await using var db = fixture.CreateDbContext();
        var eventEntity = await db.Events.SingleAsync(e => e.Id == eventId);
        Assert.True(eventEntity.Cancel().IsSuccess);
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
