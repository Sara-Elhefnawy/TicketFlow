using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketFlow.Reservations.Domain;

namespace TicketFlow.Reservations.Infrastructure.Persistence.Configurations;

public sealed class ReservationConfigurations : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.Property(r => r.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(r => r.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(r => r.EventId).HasColumnName("event_id").IsRequired();
        builder.Property(r => r.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(r => r.ExpiresAtUtc).HasColumnName("expires_at_utc").IsRequired();

        builder.OwnsMany(r => r.Seats, s =>
        {
            s.ToTable("reservation_seats");
            s.WithOwner().HasForeignKey(x => x.ReservationId).HasConstraintName("FK_reservation_seats");
            s.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            s.Property(x => x.ReservationId).HasColumnName("reservation_id").IsRequired();
            s.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
            s.Property(x => x.SeatId).HasColumnName("seat_id").IsRequired();

            s.HasKey(x => new { x.ReservationId, x.EventId, x.SeatId }).HasName("PK_reservation_seats");

            // THE concurrency rule: only one active claim per seat per event.
            // Filtered, so expired holds (is_active = false) don't block the seat forever.
            s.HasIndex(x => new { x.EventId, x.SeatId })
                .IsUnique()
                .HasDatabaseName("ux_reservation_seats_event_seat_active")
                .HasFilter("\"is_active\" = true");
        });

        builder.Navigation(r => r.Seats).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
