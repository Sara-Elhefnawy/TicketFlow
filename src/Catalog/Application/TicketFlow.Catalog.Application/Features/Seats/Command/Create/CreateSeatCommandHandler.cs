using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Application.Features.Seats.Command.Create;

public sealed class CreateSeatCommandHandler(ICatalogDbContext dbContext, IValidator<CreateSeatCommand> validator)
{
    public async Task<Result<Guid>> Handle(CreateSeatCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<Guid>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        if (!await dbContext.Venues.AnyAsync(v => v.Id == request.VenueId, ct))
            return VenueErrors.NotFound;

        var normalizedRow = request.Row.Trim().ToUpperInvariant();
        if (await dbContext.Seats.AnyAsync(
                s => s.VenueId == request.VenueId
                    && s.Row == normalizedRow
                    && s.Number == request.Number,
                ct))
            return SeatErrors.SeatAlreadyExists;

        var seatNumber = new SeatNumber(request.Row, request.Number);
        var seat = Seat.Create(request.VenueId, seatNumber, request.Section);
        if (seat.IsFailure)
            return seat.Error!;

        dbContext.Seats.Add(seat.Value);
        await dbContext.SaveChangesAsync(ct);

        return Result<Guid>.Created(seat.Value.Id);
    }
}
