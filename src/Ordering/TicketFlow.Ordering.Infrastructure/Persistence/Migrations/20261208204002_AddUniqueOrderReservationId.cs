using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketFlow.Ordering.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261208204002_AddUniqueOrderReservationId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_orders_reservation_id",
            schema: "ordering",
            table: "orders",
            column: "reservation_id",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_orders_reservation_id",
            schema: "ordering",
            table: "orders");
    }
}
