using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Infrastructure.Persistence.Configurations;

public sealed class EventConfigurations : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(e => e.Title).HasColumnName("title").HasMaxLength(Event.TitleMaxLength).IsRequired();
        builder.Property(e => e.Description).HasColumnName("description").HasMaxLength(Event.DescriptionMaxLength).IsRequired();
        builder.Property(e => e.VenueId).HasColumnName("venue_id").IsRequired();
        builder.Property(e => e.StartsAtUtc).HasColumnName("starts_at_utc").IsRequired();
        builder.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(50).IsRequired();

        builder.OwnsMany(e => e.Prices, ep =>
        {
            ep.ToTable("event_prices");

            ep.WithOwner().HasForeignKey(p => p.EventId);

            ep.HasKey(p => new { p.EventId, p.Section });

            ep.Property(p => p.EventId).HasColumnName("event_id");
            ep.Property(p => p.Section).HasColumnName("section").HasMaxLength(EventPrice.SectionMaxLength).IsRequired();

            ep.OwnsOne(p => p.Price, money =>
            {
                money.Property(m => m.Amount).HasColumnName("price_amount").HasPrecision(18, 2).IsRequired();
                money.Property(m => m.Currency).HasColumnName("price_currency").HasMaxLength(3).IsRequired();
            });
        });

        // so EF fills the _prices field and never tries to use the read-only property
        builder.Navigation(e => e.Prices).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne<Venue>().WithMany().HasForeignKey(e => e.VenueId)
            .OnDelete(DeleteBehavior.Restrict); // a venue with events can't be deleted
    }
}
