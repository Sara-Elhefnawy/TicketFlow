using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Domain;

public sealed class Seat : Entity<Guid>
{
    public const int RowMaxLength = 16;
    public const int SectionMaxLength = 100;

    public Guid VenueId { get; private set; }
    public string Section { get; private set; } = default!;

    // Stored as two real columns so SQL can filter, sort and index on them.
    public string Row { get; private set; } = default!;
    public int Number { get; private set; }

    // Computed for the domain; EF ignores it.
    public SeatNumber SeatNumber => new(Row, Number);

    private Seat() {}

    public static Result<Seat> Create(Guid venueId, SeatNumber seatNumber, string section)
    {
        if (seatNumber.Row.Length > RowMaxLength)
            return SeatErrors.InvalidRow;

        if (string.IsNullOrWhiteSpace(section))
            return SeatErrors.InvalidSection;
        if (section.Length > SectionMaxLength)
            return SeatErrors.InvalidSection;

        if (venueId == Guid.Empty)
            return SeatErrors.InvalidVenueId;

        var seat = new Seat
        {
            Id = Guid.NewGuid(),
            VenueId =  venueId,
            Section = section,
            Row = seatNumber.Row,
            Number = seatNumber.Number
        };

        return seat;
    }
}
