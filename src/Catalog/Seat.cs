using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Domain;

public sealed class Seat
{
    public Guid VenueId { get; private set; }
    public SeatNumber SeatNumber { get; private set; } = default!;
    public string Section { get; private set; } = default!;

    private Seat() {}

    public static Result<Seat> Create(Guid venueId, SeatNumber seatNumber, string section)
    {
        if (string.IsNullOrWhiteSpace(section))
            return SeatErrors.InvalidSection;

        if (venueId == Guid.Empty)
            return SeatErrors.InvalidVenueId;

        var seat = new Seat
        {
            VenueId =  venueId,
            SeatNumber = seatNumber,
            Section = section
        };

        return seat;
    }
}
