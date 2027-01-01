using TicketFlow.Reservations.Domain;
using TicketFlow.Reservations.Domain.Enums;
using TicketFlow.Reservations.Domain.Events;
using TicketFlow.SharedKernel.Errors;
using TicketFlow.SharedKernel.Results;
using Xunit;

namespace TicketFlow.Reservations.Tests;

public class ReservationTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    // Same n always gives the same Guid, so tests stay readable and repeatable.
    private static Guid SeatId(int n) => new(n, 0, 0, new byte[8]);

    private static Result<Reservation> NewHold(params int[] seatNumbers) =>
        Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(), seatNumbers.Select(SeatId).ToArray(),
            new HashSet<Guid>(), // nothing unavailable
            Now);

    [Fact]
    public void Hold_sets_expiry_to_10_minutes_and_raises_event()
    {
        var r = NewHold(1, 2);

        Assert.Equal(ReservationStatus.Active, r.Value.Status);
        Assert.Equal(Now.AddMinutes(10), r.Value.ExpiresAtUtc);
        Assert.IsType<SeatsHeld>(Assert.Single(r.Value.DomainEvents));
    }

    // One row per held seat, each one actively claiming it. The unique index relies on this.
    [Fact]
    public void Hold_creates_one_active_row_per_seat_with_the_event_id()
    {
        var eventId = Guid.NewGuid();
        var r = Reservation.Hold(Guid.NewGuid(), eventId, [SeatId(1), SeatId(2)], new HashSet<Guid>(), Now);

        Assert.Equal(2, r.Value.Seats.Count);

        foreach (var s in r.Value.Seats)
        {
            Assert.True(s.IsActive);
            Assert.Equal(eventId, s.EventId);
            Assert.Equal(r.Value.Id, s.ReservationId);
        }

        Assert.Equal([SeatId(1), SeatId(2)], r.Value.Seats.Select(s => s.SeatId));
    }

    // RULE: double hold. The seat is in the "unavailable" set, so the hold must fail.
    [Fact]
    public void Hold_fails_when_seat_is_already_held()
    {
        var held = new HashSet<Guid> { SeatId(1) };

        var result = Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(), [SeatId(1)], held, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.SeatsUnavailable, result.Error);
        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
        Assert.Contains("already held or sold", result.Error?.Message);
    }

    // RULE: one bad seat among several good ones makes the whole hold fail (all or nothing).
    [Fact]
    public void Hold_fails_when_seat_is_already_sold()
    {
        var sold = new HashSet<Guid> { SeatId(2) };

        var result = Reservation.Hold(Guid.NewGuid(), Guid.NewGuid(), new[] { SeatId(1), SeatId(2) }, sold, Now);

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

        Assert.False(r.IsExpired(Now.AddMinutes(10).AddTicks(-1)));
        Assert.True(r.IsExpired(Now.AddMinutes(10)));
    }

    // Expiring too early would free seats while the user is still paying.
    [Fact]
    public void Expire_before_deadline_fails()
    {
        var r = NewHold(1).Value;

        var result = r.Expire(Now.AddMinutes(5));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationNotExpiredYet, result.Error);
    }

    [Fact]
    public void Expire_after_deadline_sets_status_and_raises_event()
    {
        var r = NewHold(1).Value;

        var result = r.Expire(Now.AddMinutes(10));

        Assert.True(result.IsSuccess);
        Assert.Equal(ReservationStatus.Expired, r.Status);
        Assert.IsType<ReservationExpired>(r.DomainEvents.Last());
    }

    // Expiring must free the seats, otherwise the filtered unique index would block them forever.
    [Fact]
    public void Expire_releases_every_seat()
    {
        var r = NewHold(1, 2).Value;

        r.Expire(Now.AddMinutes(10));

        Assert.All(r.Seats, s => Assert.False(s.IsActive));
    }

    // Proves idempotency: a retried background job must not raise the event twice.
    [Fact]
    public void Expire_twice_does_not_raise_a_second_event()
    {
        var r = NewHold(1).Value;
        r.Expire(Now.AddMinutes(10));
        r.Expire(Now.AddMinutes(11));

        Assert.Single(r.DomainEvents.OfType<ReservationExpired>());
    }

    [Fact]
    public void Complete_before_expiry_succeeds_and_raises_event()
    {
        var r = NewHold(1).Value;

        var result = r.Complete(Now.AddMinutes(9));

        Assert.True(result.IsSuccess);
        Assert.Equal(ReservationStatus.Completed, r.Status);
        Assert.IsType<ReservationCompleted>(r.DomainEvents.Last());
    }

    // A sold seat stays claimed, so completing must NOT release the rows.
    [Fact]
    public void Complete_keeps_seats_claimed()
    {
        var r = NewHold(1, 2).Value;

        r.Complete(Now.AddMinutes(9));

        Assert.All(r.Seats, s => Assert.True(s.IsActive));
    }

    // RULE: you can't complete a hold after its time ran out, even if the background job hasn't marked it Expired yet.
    [Fact]
    public void Complete_after_expiry_fails()
    {
        var r = NewHold(1).Value;

        var result = r.Complete(Now.AddMinutes(10));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationExpired, result.Error);
    }

    // RULE: an already Expired reservation can't be completed.
    [Fact]
    public void Complete_an_expired_reservation_fails()
    {
        var r = NewHold(1).Value;
        r.Expire(Now.AddMinutes(10));

        var result = r.Complete(Now.AddMinutes(10));

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.CannotCompleteNonActiveReservation, result.Error);
    }
}
