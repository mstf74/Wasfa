using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixtypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_quantity",
                table: "RecipeIngerdients");

            migrationBuilder.AlterColumn<decimal>(
                name: "quantity",
                table: "RecipeIngerdients",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Unit",
                table: "RecipeIngerdients",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddCheckConstraint(
                name: "ck_quantity",
                table: "RecipeIngerdients",
                sql: "\"quantity\" >= 1 AND \"quantity\" <= 2000");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_quantity",
                table: "RecipeIngerdients");

            migrationBuilder.AlterColumn<int>(
                name: "quantity",
                table: "RecipeIngerdients",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Unit",
                table: "RecipeIngerdients",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddCheckConstraint(
                name: "ck_quantity",
                table: "RecipeIngerdients",
                sql: "\"quantity\" >= 1 AND \"quantity\" <= 1000");
        }
    }
}
