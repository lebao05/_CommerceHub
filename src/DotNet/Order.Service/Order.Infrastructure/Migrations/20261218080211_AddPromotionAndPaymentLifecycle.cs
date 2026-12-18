using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Order.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPromotionAndPaymentLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_orders_grand_total",
                table: "orders");

            migrationBuilder.AddColumn<decimal>(
                name: "discount_amount",
                table: "orders",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "promotion_expires_at",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "promotion_id",
                table: "orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "promotion_reservation_id",
                table: "orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_orders_discount_nonnegative",
                table: "orders",
                sql: "discount_amount >= 0 AND discount_amount <= subtotal");

            migrationBuilder.AddCheckConstraint(
                name: "ck_orders_grand_total",
                table: "orders",
                sql: "grand_total = subtotal + shipping_fee - discount_amount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$ BEGIN
                  IF EXISTS (SELECT 1 FROM orders WHERE discount_amount > 0) THEN
                    RAISE EXCEPTION 'Cannot downgrade while discounted orders exist';
                  END IF;
                END $$;
                """);
            migrationBuilder.DropCheckConstraint(
                name: "ck_orders_discount_nonnegative",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "ck_orders_grand_total",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "discount_amount",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "promotion_expires_at",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "promotion_id",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "promotion_reservation_id",
                table: "orders");

            migrationBuilder.AddCheckConstraint(
                name: "ck_orders_grand_total",
                table: "orders",
                sql: "grand_total = subtotal + shipping_fee");
        }
    }
}
