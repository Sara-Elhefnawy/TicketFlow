using TicketFlow.Reservations.Domain.Enums;
using TicketFlow.Reservations.Domain.Events;
using TicketFlow.SharedKernel;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Reservations.Domain;

public sealed class Reservation : AggregateRoot<Guid>
{
    private static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(10);
    private readonly List<ReservationSeat> _seats = [];

    public Guid UserId { get; private set; }
    public Guid EventId { get; private set; }
    public IReadOnlyList<ReservationSeat> Seats => _seats;
    public DateTime ExpiresAtUtc { get; private set; }
    public ReservationStatus Status { get; private set; }

    private List<Guid> SeatIds() => _seats.Select(s => s.SeatId).ToList();

    private Reservation() { }

    // WHY unavailableSeats is a parameter: one Reservation object can't see other reservations.
    // The caller (repository or domain service) looks up which seats are held or sold and passes them in, so the rule still lives in the domain and stays easy to unit test.
    // WHY nowUtc is a parameter: the aggregate never calls DateTime.UtcNow itself.
    // Passing time in makes expiry testable without waiting 10 real minutes.
    public static Result<Reservation> Hold(
        Guid userId,
        Guid eventId,
        IReadOnlyCollection<Guid> seatIds,
        IReadOnlySet<Guid> unavailableSeats,
        DateTime nowUtc)
    {
        if (seatIds.Count == 0)
            return ReservationErrors.NoSeatsSelected;

        // The same seat twice in one request is a client mistake.
        // This works because SeatNumber has value equality.
        if (seatIds.Distinct().Count() != seatIds.Count)
            return ReservationErrors.DuplicateSeats;

        if (seatIds.Any(unavailableSeats.Contains))
            return ReservationErrors.SeatsUnavailable;

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            EventId = eventId,
            ExpiresAtUtc = nowUtc + HoldDuration,
            Status = ReservationStatus.Active
        };

        foreach (var seatId in seatIds)
            reservation._seats.Add(ReservationSeat.Create(reservation.Id, reservation.EventId, seatId));

        reservation.Raise(new SeatsHeld(
            reservation.Id, eventId, userId, reservation.SeatIds(), reservation.ExpiresAtUtc));

        return Result<Reservation>.Ok(reservation);
    }

    // ">=" so the hold is expired exactly AT the 10 minute mark, not after.
    public bool IsExpired(DateTime nowUtc) => nowUtc >= ExpiresAtUtc;

    // Called by a background service that frees old holds.
    public Result Expire(DateTime nowUtc)
    {
        if (Status != ReservationStatus.Active)
            return Result.Ok();

        if (!IsExpired(nowUtc))
            return ReservationErrors.ReservationNotExpiredYet;

        Status = ReservationStatus.Expired;
        foreach (var seat in _seats)
            seat.Release();
        Raise(new ReservationExpired(Id, EventId, Seats));

        return Result.Ok();
    }

    public Result Complete(DateTime nowUtc)
    {
        if (Status != ReservationStatus.Active)
            return ReservationErrors.CannotCompleteNonActiveReservation;

        // Even if the background job hasn't run yet, a hold past its time must not be completable: otherwise someone could "buy" seats that may already have been given to another user.
        if (IsExpired(nowUtc))
            return ReservationErrors.ReservationExpired;

        Status = ReservationStatus.Completed;
        Raise(new ReservationCompleted(Id, EventId, Seats));

        return Result.Ok();
    }
}
