using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Promotion.Infrastructure.Persistence;

#nullable disable

namespace Promotion.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PromotionDbContext))]
[Migration("20270101000001_RemovePromotionReservationRequestHash")]
public partial class RemovePromotionReservationRequestHash : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "request_hash", table: "promotion_reservations");

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<string>(
            name: "request_hash",
            table: "promotion_reservations",
            type: "text",
            nullable: false,
            defaultValue: "");
}
