using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Merchandise.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProductCategoriesOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_product_categories_product_id_position",
                table: "product_categories");

            migrationBuilder.Sql(
                """
                INSERT INTO product_categories (product_id, category_id, position)
                SELECT id, category_id, 0
                FROM products
                ON CONFLICT (product_id, category_id) DO NOTHING;

                WITH ranked_categories AS (
                    SELECT
                        pc.product_id,
                        pc.category_id,
                        ROW_NUMBER() OVER (
                            PARTITION BY pc.product_id
                            ORDER BY
                                CASE WHEN pc.category_id = p.category_id THEN 0 ELSE 1 END,
                                pc.position,
                                pc.category_id
                        ) - 1 AS new_position
                    FROM product_categories pc
                    INNER JOIN products p ON p.id = pc.product_id
                )
                UPDATE product_categories pc
                SET position = ranked_categories.new_position
                FROM ranked_categories
                WHERE pc.product_id = ranked_categories.product_id
                  AND pc.category_id = ranked_categories.category_id;
                """);

            migrationBuilder.CreateIndex(
                name: "ix_product_categories_product_id_position",
                table: "product_categories",
                columns: new[] { "product_id", "position" },
                unique: true);

            migrationBuilder.DropIndex(
                name: "ix_products_category_id",
                table: "products");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "category_id",
                table: "products",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE products p
                SET category_id = pc.category_id
                FROM product_categories pc
                WHERE pc.product_id = p.id AND pc.position = 0;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "category_id",
                table: "products",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_products_category_id",
                table: "products",
                column: "category_id");

            migrationBuilder.DropIndex(
                name: "ix_product_categories_product_id_position",
                table: "product_categories");

            migrationBuilder.Sql(
                """
                DELETE FROM product_categories pc
                USING products p
                WHERE pc.product_id = p.id AND pc.category_id = p.category_id;

                WITH ranked_categories AS (
                    SELECT
                        product_id,
                        category_id,
                        ROW_NUMBER() OVER (
                            PARTITION BY product_id
                            ORDER BY position, category_id
                        ) - 1 AS new_position
                    FROM product_categories
                )
                UPDATE product_categories pc
                SET position = ranked_categories.new_position
                FROM ranked_categories
                WHERE pc.product_id = ranked_categories.product_id
                  AND pc.category_id = ranked_categories.category_id;
                """);

            migrationBuilder.CreateIndex(
                name: "ix_product_categories_product_id_position",
                table: "product_categories",
                columns: new[] { "product_id", "position" },
                unique: true);
        }
    }
}
