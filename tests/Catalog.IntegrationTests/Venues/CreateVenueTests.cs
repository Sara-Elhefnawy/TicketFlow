using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Venues.Command.Create;
using Xunit;

namespace TicketFlow.Catalog.IntegrationTests.Venues;

public sealed class CreateVenueTests(CatalogDatabaseFixture fixture) : IClassFixture<CatalogDatabaseFixture>
{
    [Fact]
    public async Task Creates_venue_and_persists_all_fields()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CreateVenueCommandHandler(db, new CreateVenueCommandValidator()).Handle(
            new CreateVenueCommand("Grand Arena", "Cairo", "Main Street"), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Venues.SingleAsync(v => v.Id == result.Value);
        Assert.Equal("Grand Arena", saved.Name);
        Assert.Equal("Cairo", saved.City);
        Assert.Equal("Main Street", saved.Address);
    }

    [Theory]
    [InlineData("", "Cairo", "Main Street")]
    [InlineData(" ", "Cairo", "Main Street")]
    [InlineData("Name", "", "Main Street")]
    [InlineData("Name", " ", "Main Street")]
    [InlineData("Name", "Cairo", "")]
    [InlineData("Name", "Cairo", " ")]
    public async Task Validation_rejects_blank_required_fields(string name, string city, string address)
    {
        var before = await CountVenuesAsync();
        var validation = await new CreateVenueCommandValidator().ValidateAsync(
            new CreateVenueCommand(name, city, address));

        Assert.False(validation.IsValid);
        Assert.Equal(before, await CountVenuesAsync());
    }

    [Fact]
    public async Task Validation_rejects_overlength_fields()
    {
        var before = await CountVenuesAsync();
        var validation = await new CreateVenueCommandValidator().ValidateAsync(
            new CreateVenueCommand(new string('N', 129), new string('C', 129), new string('A', 129)));

        Assert.False(validation.IsValid);
        Assert.Equal(before, await CountVenuesAsync());
    }

    [Theory]
    [InlineData("", "Cairo", "Main Street")]
    [InlineData("Name", "", "Main Street")]
    [InlineData("Name", "Cairo", "")]
    public async Task Domain_rejects_blank_fields(string name, string city, string address)
    {
        await using var db = fixture.CreateDbContext();
        var before = await db.Venues.CountAsync();
        var result = await new CreateVenueCommandHandler(db, new CreateVenueCommandValidator()).Handle(
            new CreateVenueCommand(name, city, address), CancellationToken.None);

        Assert.True(result.IsFailure);
        await using var verifyDb = fixture.CreateDbContext();
        Assert.Equal(before, await verifyDb.Venues.CountAsync());
    }

    private async Task<int> CountVenuesAsync()
    {
        await using var db = fixture.CreateDbContext();
        return await db.Venues.CountAsync();
    }
}
