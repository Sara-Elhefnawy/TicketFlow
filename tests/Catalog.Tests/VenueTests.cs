using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Errors;
using Xunit;

namespace TicketFlow.Catalog.Tests;

public sealed class VenueTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_blank_name_returns_error(string name)
    {
        var result = Venue.Create(name, "Cairo", "1 Nile Street");

        Assert.True(result.IsFailure);
        Assert.Equal(VenueErrors.InvalidName, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_blank_city_returns_error(string city)
    {
        var result = Venue.Create("Opera House", city, "1 Nile Street");

        Assert.True(result.IsFailure);
        Assert.Equal(VenueErrors.InvalidCity, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_blank_address_returns_error(string address)
    {
        var result = Venue.Create("Opera House", "Cairo", address);

        Assert.True(result.IsFailure);
        Assert.Equal(VenueErrors.InvalidAddress, result.Error);
    }

    [Fact]
    public void create_valid_venue_sets_all_fields_and_generates_an_id()
    {
        var result = Venue.Create("Opera House", "Cairo", "1 Nile Street");

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal("Opera House", result.Value.Name);
        Assert.Equal("Cairo", result.Value.City);
        Assert.Equal("1 Nile Street", result.Value.Address);
    }
}
