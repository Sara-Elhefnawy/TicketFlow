using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Seats.Command.Create;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using TicketFlow.Catalog.Domain.Errors;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Seats;

public sealed class CreateSeatTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Creates_seat_for_existing_venue_and_persists_normalized_row()
    {
        var venueId = await SeedVenueAsync();
        await using var db = fixture.CreateDbContext();

        var result = await new CreateSeatCommandHandler(db, new CreateSeatCommandValidator()).Handle(
            new CreateSeatCommand(venueId, "  a1 ", 12, "VIP"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Seats.SingleAsync(s => s.Id == result.Value);
        Assert.Equal("A1", saved.Row);
        Assert.Equal(12, saved.Number);
        Assert.Equal("VIP", saved.Section);
    }

    [Fact]
    public async Task Fails_when_venue_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var before = await db.Seats.CountAsync();

        var result = await new CreateSeatCommandHandler(db, new CreateSeatCommandValidator()).Handle(
            new CreateSeatCommand(Guid.NewGuid(), "A", 1, "VIP"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(VenueErrors.NotFound.Code, result.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Seats.CountAsync());
    }

    [Fact]
    public async Task Fails_when_same_venue_row_and_number_already_exists()
    {
        var venueId = await SeedVenueAsync();
        await using (var db = fixture.CreateDbContext())
        {
            var first = await new CreateSeatCommandHandler(db, new CreateSeatCommandValidator()).Handle(
                new CreateSeatCommand(venueId, "a1", 12, "VIP"), CancellationToken.None);
            Assert.True(first.IsSuccess);
        }

        await using var secondDb = fixture.CreateDbContext();
        var second = await new CreateSeatCommandHandler(secondDb, new CreateSeatCommandValidator()).Handle(
            new CreateSeatCommand(venueId, " A1 ", 12, "VIP"), CancellationToken.None);

        Assert.True(second.IsFailure);
        Assert.Equal(SeatErrors.SeatAlreadyExists.Code, second.Error!.Code);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(1, await verifyDb.Seats.CountAsync(s => s.VenueId == venueId));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("12345678901234567")]
    public async Task Validation_rejects_invalid_row(string row)
    {
        await using var beforeDb = fixture.CreateDbContext();
        var before = await beforeDb.Seats.CountAsync();
        var validation = await new CreateSeatCommandValidator().ValidateAsync(
            new CreateSeatCommand(Guid.NewGuid(), row, 1, "VIP"));
        Assert.False(validation.IsValid);
        await AssertSeatCountUnchangedAsync(before);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Validation_rejects_non_positive_number(int number)
    {
        await using var beforeDb = fixture.CreateDbContext();
        var before = await beforeDb.Seats.CountAsync();
        var validation = await new CreateSeatCommandValidator().ValidateAsync(
            new CreateSeatCommand(Guid.NewGuid(), "A", number, "VIP"));
        Assert.False(validation.IsValid);
        await AssertSeatCountUnchangedAsync(before);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Section")]
    public async Task Validation_rejects_invalid_section(string section)
    {
        await using var beforeDb = fixture.CreateDbContext();
        var before = await beforeDb.Seats.CountAsync();
        var sectionToValidate = section.Length == 7 ? new string('S', 101) : section;
        var validation = await new CreateSeatCommandValidator().ValidateAsync(
            new CreateSeatCommand(Guid.NewGuid(), "A", 1, sectionToValidate));
        Assert.False(validation.IsValid);
        await AssertSeatCountUnchangedAsync(before);
    }

    [Fact]
    public async Task Validation_rejects_empty_venue_id()
    {
        await using var beforeDb = fixture.CreateDbContext();
        var before = await beforeDb.Seats.CountAsync();
        var validation = await new CreateSeatCommandValidator().ValidateAsync(
            new CreateSeatCommand(Guid.Empty, "A", 1, "VIP"));
        Assert.False(validation.IsValid);
        await AssertSeatCountUnchangedAsync(before);
    }

    private async Task<Guid> SeedVenueAsync()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CreateVenueCommandHandler(db, new CreateVenueCommandValidator()).Handle(
            new CreateVenueCommand("Arena", "Cairo", "Street"), CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task AssertSeatCountUnchangedAsync(int before)
    {
        await using var db = fixture.CreateDbContext();
        Assert.Equal(before, await db.Seats.CountAsync());
    }
}
