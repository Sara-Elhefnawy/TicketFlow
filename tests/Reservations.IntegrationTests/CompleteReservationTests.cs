using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Application.Features.Reservations.Commands.Complete;
using TicketFlow.Reservations.Domain;
using TicketFlow.Reservations.Domain.Enums;
using Xunit;

namespace TicketFlow.Reservations.IntegrationTests;

public sealed class CompleteReservationTests(ReservationsDatabaseFixture fixture) : IClassFixture<ReservationsDatabaseFixture>
{
    [Fact]
    public async Task Completes_active_reservation_before_expiry()
    {
        var reservationId = await SeedAsync(ReservationStatus.Active);

        await using var db = fixture.CreateDbContext();
        var result = await new CompleteReservationCommandHandler(db, new CompleteReservationCommandValidator()).Handle(
            new CompleteReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsSuccess);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
        Assert.Equal(ReservationStatus.Completed, saved.Status);
        Assert.All(saved.Seats, seat => Assert.True(seat.IsActive));
    }

    [Fact]
    public async Task Fails_when_reservation_not_found()
    {
        await using var db = fixture.CreateDbContext();
        var result = await new CompleteReservationCommandHandler(db, new CompleteReservationCommandValidator()).Handle(
            new CompleteReservationCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationNotFound.Code, result.Error!.Code);
    }

    [Fact]
    public async Task Fails_when_reservation_is_expired_by_status()
    {
        var reservationId = await SeedAsync(ReservationStatus.Expired);
        await AssertNonActiveFailureAsync(reservationId);
    }

    [Fact]
    public async Task Fails_when_reservation_is_completed_already()
    {
        var reservationId = await SeedAsync(ReservationStatus.Completed);
        await AssertNonActiveFailureAsync(reservationId);
    }

    [Fact]
    public async Task Fails_when_active_reservation_reaches_expiry()
    {
        var reservationId = await SeedAsync(ReservationStatus.Active);

        await using (var db = fixture.CreateDbContext())
        {
            var reservation = await db.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId);
            db.Entry(reservation).Property("ExpiresAtUtc").CurrentValue = DateTime.UtcNow.AddMinutes(-1);
            await db.SaveChangesAsync();
        }

        await using var verifyDb = fixture.CreateDbContext();
        var result = await new CompleteReservationCommandHandler(verifyDb, new CompleteReservationCommandValidator()).Handle(
            new CompleteReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.ReservationExpired.Code, result.Error!.Code);

        await using var assertDb = fixture.CreateDbContext();
        Assert.Equal(ReservationStatus.Active, (await assertDb.Reservations.SingleAsync(r => r.Id == reservationId)).Status);
    }

    private async Task AssertNonActiveFailureAsync(Guid reservationId)
    {
        await using var db = fixture.CreateDbContext();
        var before = (await db.Reservations.Include(r => r.Seats).SingleAsync(r => r.Id == reservationId)).Status;
        var result = await new CompleteReservationCommandHandler(db, new CompleteReservationCommandValidator()).Handle(
            new CompleteReservationCommand(reservationId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ReservationErrors.CannotCompleteNonActiveReservation.Code, result.Error!.Code);

        await using var verifyDb = fixture.CreateDbContext();
        var saved = await verifyDb.Reservations.SingleAsync(r => r.Id == reservationId);
        Assert.Equal(before, saved.Status);
    }

    private async Task<Guid> SeedAsync(ReservationStatus status)
    {
        var held = Reservation.Hold(
            Guid.NewGuid(), Guid.NewGuid(), [Guid.NewGuid()], new HashSet<Guid>(), DateTime.UtcNow);
        Assert.True(held.IsSuccess);
        var reservation = held.Value;

        if (status == ReservationStatus.Completed)
            Assert.True(reservation.Complete(DateTime.UtcNow).IsSuccess);
        if (status == ReservationStatus.Expired)
            Assert.True(reservation.Expire(DateTime.UtcNow.AddMinutes(11)).IsSuccess);

        await using var db = fixture.CreateDbContext();
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();
        return reservation.Id;
    }
}
