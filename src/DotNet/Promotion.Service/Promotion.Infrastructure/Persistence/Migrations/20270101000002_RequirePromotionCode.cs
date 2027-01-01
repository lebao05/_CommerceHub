using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Promotion.Infrastructure.Persistence;

#nullable disable

namespace Promotion.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PromotionDbContext))]
[Migration("20270101000002_RequirePromotionCode")]
public partial class RequirePromotionCode : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE promotions SET code = 'AUTO-' || id::text WHERE code IS NULL");
        migrationBuilder.AlterColumn<string>(
            name: "code",
            table: "promotions",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64,
            oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AlterColumn<string>(
            name: "code",
            table: "promotions",
            type: "character varying(64)",
            maxLength: 64,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64);
}
