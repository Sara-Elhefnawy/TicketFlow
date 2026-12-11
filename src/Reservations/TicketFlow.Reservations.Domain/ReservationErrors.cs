using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Reservations.Domain;

public static class ReservationErrors
{
    public static readonly Error NoSeatsSelected = new(
        "Reservation.NoSeatsSelected", "Select at least one seat.", ErrorType.Validation);

    public static readonly Error DuplicateSeats = new(
        "Reservation.DuplicateSeats", "Duplicate seats in request.", ErrorType.Validation);

    public static readonly Error SeatsUnavailable = new("Reservation.SeatsUnavailable",
        "One or more selected seats are already held or sold.", ErrorType.Conflict);

    public static readonly Error ReservationNotExpiredYet = new("Reservation.ReservationNotExpiredYet",
        "Reservation has not expired yet.", ErrorType.Validation);

    public static readonly Error CannotCompleteNonActiveReservation = new(
        "Reservation.CannotCompleteNonActiveReservation", "Only an active reservation can be completed.",
        ErrorType.Validation);

    public static readonly Error ReservationExpired = new("Reservation.ReservationExpired",
        "Reservation has expired and can no longer be completed.", ErrorType.Validation);

    public static readonly Error ReservationNotFound = new ("Reservation.ReservationNotFound", "Reservation with this id is not found.", ErrorType.NotFound);
}
