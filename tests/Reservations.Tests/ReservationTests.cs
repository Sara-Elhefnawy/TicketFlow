using TicketFlow.Reservations.Domain;
using TicketFlow.Reservations.Domain.Enums;
using TicketFlow.Reservations.Domain.Events;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;
using Xunit;

namespace TicketFlow.Reservations.Tests;

public class ReservationTests
{
    private static readonly DateTime _now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static SeatNumber Seat(int n) => new("A", n);

    private static Result<Reservation> NewHold(params int[] seatNumbers) =>
        Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(), seatNumbers.Select(Seat).ToArray(),
            new HashSet<SeatNumber>(), // nothing unavailable
            _now);

    // Happy path: shows the expiry is exactly +10 minutes and that an event was recorded.
    [Fact]
    public void Hold_sets_expiry_to_10_minutes_and_raises_event()
    {
        var r = NewHold(1, 2);

        Assert.Equal(ReservationStatus.Active, r.Value.Status);
        Assert.Equal(_now.AddMinutes(10), r.Value.ExpiresAtUtc);
        Assert.IsType<SeatsHeld>(Assert.Single(r.Value.DomainEvents));
    }

    // RULE: double hold. The seat is in the "unavailable" set (someone else
    // holds it), so the hold must fail.
    [Fact]
    public void Hold_throws_when_seat_is_already_held()
    {
        var held = new HashSet<SeatNumber> { Seat(1) };

        var result = Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(), [Seat(1)], held, _now);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.SeatsUnavailable, result.Error);
        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
        Assert.Contains("already held or sold", result.Error?.Message);
    }

    // RULE: sold seat. One bad seat among several good ones makes the whole hold fail (all or nothing).
    [Fact]
    public void Hold_fails_when_seat_is_already_sold()
    {
        var sold = new HashSet<SeatNumber> { Seat(2) };

        var result = Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(),
            new[] { Seat(1), Seat(2) }, sold, _now);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.SeatsUnavailable, result.Error);
    }

    [Fact]
    public void Hold_fails_on_duplicate_seats_in_request()
    {
        var result = NewHold(1, 1);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.DuplicateSeats, result.Error);
    }

    [Fact]
    public void Hold_fails_when_no_seats()
    {
        var result = NewHold();

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.NoSeatsSelected, result.Error);
    }

    // RULE: expiry boundary. One tick before 10 minutes it is still valid; at exactly 10 minutes it's expired.
    [Fact]
    public void IsExpired_is_false_just_before_and_true_at_ten_minutes()
    {
        var r = NewHold(1).Value;

        Assert.False(r.IsExpired(_now.AddMinutes(10).AddTicks(-1)));
        Assert.True(r.IsExpired(_now.AddMinutes(10)));
    }

    // Expiring too early would free seats while the user is still paying.
    [Fact]
    public void Expire_before_deadline_fails()
    {
        var r = NewHold(1).Value;

        var result = r.Expire(_now.AddMinutes(5));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationNotExpiredYet, result.Error);
    }

    [Fact]
    public void Expire_after_deadline_sets_status_and_raises_event()
    {
        var r = NewHold(1).Value;

        var result = r.Expire(_now.AddMinutes(10));

        Assert.True(result.IsSuccess);
        Assert.Equal(ReservationStatus.Expired, r.Status);
        Assert.IsType<ReservationExpired>(r.DomainEvents.Last());
    }

    // Proves idempotency: a retried background job must not raise the event twice.
    [Fact]
    public void Expire_twice_does_not_raise_a_second_event()
    {
        var r = NewHold(1).Value;
        r.Expire(_now.AddMinutes(10));
        r.Expire(_now.AddMinutes(11));

        Assert.Single(r.DomainEvents.OfType<ReservationExpired>());
    }

    [Fact]
    public void Complete_before_expiry_succeeds_and_raises_event()
    {
        var r = NewHold(1).Value;

        var result = r.Complete(_now.AddMinutes(9));

        Assert.True(result.IsSuccess);
        Assert.Equal(ReservationStatus.Completed, r.Status);
        Assert.IsType<ReservationCompleted>(r.DomainEvents.Last());
    }

    // RULE: you can't complete a hold after its time ran out, even if the background job hasn't marked it Expired yet.
    [Fact]
    public void Complete_after_expiry_fails()
    {
        var r = NewHold(1).Value;

        var result = r.Complete(_now.AddMinutes(10));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationExpired, result.Error);
    }

    // RULE: an already Expired reservation can't be completed.
    [Fact]
    public void Complete_an_expired_reservation_fails()
    {
        var r = NewHold(1).Value;
        r.Expire(_now.AddMinutes(10));

        var result = r.Complete(_now.AddMinutes(10));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.CannotCompleteNonActiveReservation, result.Error);
    }
}
