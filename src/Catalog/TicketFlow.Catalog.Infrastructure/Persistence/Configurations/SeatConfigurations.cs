using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Infrastructure.Persistence.Configurations;

public sealed class SeatConfigurations : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("seats");
        builder.HasKey(s => s.Id);

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Ignore(s => s.SeatNumber); // computed from Row + Number, not data

        builder.Property(s => s.VenueId).HasColumnName("venue_id").IsRequired();
        builder.Property(s => s.Section).HasColumnName("section").HasMaxLength(Seat.SectionMaxLength).IsRequired();
        builder.Property(s => s.Row).HasColumnName("row").HasMaxLength(Seat.RowMaxLength).IsRequired();
        builder.Property(s => s.Number).HasColumnName("number").IsRequired();

        builder.HasIndex(s => new { s.VenueId, s.Row, s.Number }).IsUnique().HasDatabaseName("ux_seats_venue_row_number");

        builder.HasOne<Venue>().WithMany().HasForeignKey(s => s.VenueId)
            .OnDelete(DeleteBehavior.Restrict); // deleting a venue must fail while it still has seats
    }
}
