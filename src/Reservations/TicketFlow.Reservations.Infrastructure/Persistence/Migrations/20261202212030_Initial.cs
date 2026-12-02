using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketFlow.Reservations.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "reservations");

        migrationBuilder.CreateTable(
            name: "reservations",
            schema: "reservations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                event_id = table.Column<Guid>(type: "uuid", nullable: false),
                expires_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reservations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "reservation_seats",
            schema: "reservations",
            columns: table => new
            {
                reservation_id = table.Column<Guid>(type: "uuid", nullable: false),
                event_id = table.Column<Guid>(type: "uuid", nullable: false),
                seat_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reservation_seats", x => new { x.reservation_id, x.event_id, x.seat_id });
                table.ForeignKey(
                    name: "FK_reservation_seats",
                    column: x => x.reservation_id,
                    principalSchema: "reservations",
                    principalTable: "reservations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ux_reservation_seats_event_seat_active",
            schema: "reservations",
            table: "reservation_seats",
            columns: new[] { "event_id", "seat_id" },
            unique: true,
            filter: "\"is_active\" = true");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "reservation_seats",
            schema: "reservations");

        migrationBuilder.DropTable(
            name: "reservations",
            schema: "reservations");
    }
}
