using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Verle.Data.Migrations
{
    /// <inheritdoc />
    public partial class Id1cMovedFromCounterpartsToLegals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_counterpart_id1c",
                table: "counterparts");

            migrationBuilder.DropColumn(
                name: "id1c",
                table: "counterparts");

            migrationBuilder.AddColumn<string>(
                name: "id1c",
                table: "legals",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ux_legal_id1c",
                table: "legals",
                column: "id1c",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_legal_id1c",
                table: "legals");

            migrationBuilder.DropColumn(
                name: "id1c",
                table: "legals");

            migrationBuilder.AddColumn<string>(
                name: "id1c",
                table: "counterparts",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ux_counterpart_id1c",
                table: "counterparts",
                column: "id1c",
                unique: true);
        }
    }
}
