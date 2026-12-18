using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Merchandise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOptionValuePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "price",
                table: "product_option_values",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "price",
                table: "product_option_values");
        }
    }
}
