using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Order.Infrastructure.Migrations;

public partial class AddOrderReviews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "order_reviews",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                order_id = table.Column<Guid>(type: "uuid", nullable: false),
                order_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                product_id = table.Column<Guid>(type: "uuid", nullable: false),
                rating = table.Column<int>(type: "integer", nullable: false),
                content = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_order_reviews", x => x.id);
                table.CheckConstraint("ck_order_reviews_content", "length(trim(content)) BETWEEN 1 AND 5000");
                table.CheckConstraint("ck_order_reviews_rating", "rating BETWEEN 1 AND 5");
                table.ForeignKey("fk_order_reviews_order_items_order_item_id", x => x.order_item_id,
                    "order_items", "id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("fk_order_reviews_orders_order_id", x => x.order_id,
                    "orders", "id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "order_review_media",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                review_id = table.Column<Guid>(type: "uuid", nullable: false),
                media_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                url = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                storage_key = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                content_type = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                size_bytes = table.Column<long>(type: "bigint", nullable: false),
                display_order = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_order_review_media", x => x.id);
                table.CheckConstraint("ck_order_review_media_size_positive", "size_bytes > 0");
                table.CheckConstraint("ck_order_review_media_type", "media_type IN ('Image', 'Video')");
                table.ForeignKey("fk_order_review_media_order_reviews_review_id", x => x.review_id,
                    "order_reviews", "id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("ix_order_reviews_customer_created", "order_reviews", new[] { "customer_id", "created_at" });
        migrationBuilder.CreateIndex("ix_order_reviews_product_created", "order_reviews", new[] { "product_id", "created_at" });
        migrationBuilder.CreateIndex("ux_order_reviews_order_item", "order_reviews", "order_item_id", unique: true);
        migrationBuilder.CreateIndex("ix_order_review_media_review_order", "order_review_media", new[] { "review_id", "display_order" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "order_review_media");
        migrationBuilder.DropTable(name: "order_reviews");
    }
}
