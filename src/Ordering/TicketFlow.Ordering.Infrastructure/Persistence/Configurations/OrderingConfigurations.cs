using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketFlow.Ordering.Domain;

namespace TicketFlow.Ordering.Infrastructure.Persistence.Configurations;

public sealed class OrderingConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(o => o.ReservationId).HasColumnName("reservation_id");
        builder.Property(o => o.PaymentDeadlineUtc).HasColumnName("payment_deadline_utc");
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(50);

        builder.OwnsOne(o => o.Total, money =>
        {
            money.Property(m => m.Amount).HasColumnName("total_amount").HasPrecision(18, 2).IsRequired();
            money.Property(m => m.Currency).HasColumnName("total_currency").HasMaxLength(3).IsRequired();
        });

        builder.HasIndex(o => o.ReservationId).IsUnique();
    }
}
