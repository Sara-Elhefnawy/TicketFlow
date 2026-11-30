using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Catalog.Tests;

public sealed class SeatTests
{
    // SeatNumber validates itself in its constructor, so here it is always valid.
    // These tests only cover the rules that belong to Seat.
    private static readonly SeatNumber A1 = new("A", 1);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void create_blank_section_returns_error(string section)
    {
        var result = Seat.Create(Guid.NewGuid(), A1, section);

        Assert.True(result.IsFailure);
        Assert.Equal(SeatErrors.InvalidSection, result.Error);
    }

    [Fact]
    public void create_empty_venue_returns_error()
    {
        var result = Seat.Create(Guid.Empty, A1, "VIP");

        Assert.True(result.IsFailure);
        Assert.Equal(SeatErrors.InvalidVenueId, result.Error);
    }

    [Fact]
    public void create_valid_seat_sets_all_fields()
    {
        var venueId = Guid.NewGuid();

        var result = Seat.Create(venueId, A1, "VIP");

        Assert.True(result.IsSuccess);
        Assert.Equal(venueId, result.Value.VenueId);
        Assert.Equal(A1, result.Value.SeatNumber); // compared by value, because SeatNumber is a value object
        Assert.Equal("VIP", result.Value.Section);
    }
}
