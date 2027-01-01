using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Promotion.Infrastructure.Persistence;

#nullable disable

namespace Promotion.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PromotionDbContext))]
[Migration("20270101000000_RemovePromotionOrderWorkflow")]
public partial class RemovePromotionOrderWorkflow : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "promotion_order_workflows");

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "promotion_order_workflows",
            columns: table => new
            {
                order_id = table.Column<Guid>(type: "uuid", nullable: false),
                decision = table.Column<string>(type: "jsonb", nullable: true),
                settlement = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_promotion_order_workflows", x => x.order_id));
    }
}
