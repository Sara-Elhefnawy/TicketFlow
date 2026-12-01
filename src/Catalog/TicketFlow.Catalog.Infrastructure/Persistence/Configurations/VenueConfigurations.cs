using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketFlow.Catalog.Domain;

namespace TicketFlow.Catalog.Infrastructure.Persistence.Configurations;

public sealed class VenueConfigurations : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.ToTable("venues");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(v => v.Name).HasColumnName("name").HasMaxLength(128).IsRequired();
        builder.Property(v => v.City).HasColumnName("city").HasMaxLength(128).IsRequired();
        builder.Property(v => v.Address).HasColumnName("address").HasMaxLength(128).IsRequired();
    }
}
