/*
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Errors;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Events;

public sealed class SetEventPriceTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Sets_price_in_draft_event_and_persists_replacement()
    {
        var eventId = await SeedDraftAsync();
        await using var db = fixture.CreateDbContext();
        var handler = new SetEventPriceCommandHandler(db, new SetEventPriceCommandValidator());

        Assert.True((await handler.Handle(new SetEventPriceCommand(eventId, " VIP ", 100m, "EGP"), CancellationToken.None)).IsSuccess);
        Assert.True((await handler.Handle(new SetEventPriceCommand(eventId, "vip", 150m, "EGP"), CancellationToken.None)).IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
        Assert.Single(saved.Prices);
        Assert.Equal(150m, saved.Prices[0].Price.Amount);
    }

    [Fact]
    public async Task Fails_when_event_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new SetEventPriceCommandHandler(db, new SetEventPriceCommandValidator()).Handle(
            new SetEventPriceCommand(Guid.NewGuid(), "VIP", 100m, "EGP"), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal(EventErrors.NotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_event_is_not_draft()
    {
        var eventId = await SeedOnSaleAsync();
        await AssertPriceFailureAsync(eventId, "VIP", 200m, "EGP", EventErrors.StatusMustBeDraft);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Fails_when_section_is_blank(string section)
    {
        var eventId = await SeedDraftAsync();
        await AssertPriceFailureAsync(eventId, section, 100m, "EGP", EventPriceErrors.InvalidSection);
    }

    [Fact]
    public async Task Fails_when_section_is_overlength()
    {
        var eventId = await SeedDraftAsync();
        await AssertPriceFailureAsync(eventId, new string('S', 101), 100m, "EGP", EventPriceErrors.InvalidSection);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Fails_when_amount_is_not_positive(decimal amount)
    {
        var eventId = await SeedDraftAsync();
        if (amount < 0)
        {
            var validation = await new SetEventPriceCommandValidator().ValidateAsync(
                new SetEventPriceCommand(eventId, "VIP", amount, "EGP"));
            Assert.False(validation.IsValid);
            return;
        }
        await AssertPriceFailureAsync(eventId, "VIP", amount, "EGP", EventPriceErrors.InvalidPrice);
    }

    [Theory]
    [InlineData("")]
    [InlineData("EG")]
    [InlineData("EGYPT")]
    [InlineData("12A")]
    [InlineData("e1p")]
    public async Task Validation_rejects_invalid_currency(string currency)
    {
        var validation = await new SetEventPriceCommandValidator().ValidateAsync(
            new SetEventPriceCommand(Guid.NewGuid(), "VIP", 100m, currency));
        Assert.False(validation.IsValid);
    }

    [Fact]
    public async Task Validation_rejects_empty_event_id()
    {
        var validation = await new SetEventPriceCommandValidator().ValidateAsync(
            new SetEventPriceCommand(Guid.Empty, "VIP", 100m, "EGP"));
        Assert.False(validation.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Section")]
    public async Task Validation_rejects_invalid_section(string section)
    {
        var sectionToValidate = section.Length == 7 ? new string('S', 101) : section;
        var validation = await new SetEventPriceCommandValidator().ValidateAsync(
            new SetEventPriceCommand(Guid.NewGuid(), sectionToValidate, 100m, "EGP"));
        Assert.False(validation.IsValid);
    }

    [Fact]
    public async Task Validation_rejects_non_positive_amount()
    {
        var validation = await new SetEventPriceCommandValidator().ValidateAsync(
            new SetEventPriceCommand(Guid.NewGuid(), "VIP", 0m, "EGP"));
        Assert.False(validation.IsValid);
    }

    private async Task AssertPriceFailureAsync(
        Guid eventId, string section, decimal amount, string currency, SharedKernel.Errors.Error expected)
    {
        await using var db = fixture.CreateDbContext();
        var before = await db.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
        var priceCount = before.Prices.Count;

        var result = await new SetEventPriceCommandHandler(db, new SetEventPriceCommandValidator()).Handle(
            new SetEventPriceCommand(eventId, section, amount, currency), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(expected.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
        Assert.Equal(priceCount, saved.Prices.Count);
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
        var eventEntity = await db.Events.Include(e => e.Prices).SingleAsync(e => e.Id == eventId);
        Assert.True(eventEntity.SetPrice("VIP", new TicketFlow.SharedKernel.ValueObjects.Money(100m, "EGP")).IsSuccess);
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
*/
