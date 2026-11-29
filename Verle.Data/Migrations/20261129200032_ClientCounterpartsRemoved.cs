using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Verle.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClientCounterpartsRemoved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "client_counterparts");

            migrationBuilder.AddColumn<long>(
                name: "client_id",
                table: "counterparts",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_counterparts_client_id",
                table: "counterparts",
                column: "client_id");

            migrationBuilder.AddForeignKey(
                name: "fk_counterparts_clients_client_id",
                table: "counterparts",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_counterparts_clients_client_id",
                table: "counterparts");

            migrationBuilder.DropIndex(
                name: "ix_counterparts_client_id",
                table: "counterparts");

            migrationBuilder.DropColumn(
                name: "client_id",
                table: "counterparts");

            migrationBuilder.CreateTable(
                name: "client_counterparts",
                columns: table => new
                {
                    client_id = table.Column<long>(type: "bigint", nullable: false),
                    counterpart_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_client_counterparts", x => new { x.client_id, x.counterpart_id });
                    table.ForeignKey(
                        name: "fk_client_counterparts_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_client_counterparts_counterparts_counterpart_id",
                        column: x => x.counterpart_id,
                        principalTable: "counterparts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_client_counterparts_counterpart_id",
                table: "client_counterparts",
                column: "counterpart_id");
        }
    }
}
