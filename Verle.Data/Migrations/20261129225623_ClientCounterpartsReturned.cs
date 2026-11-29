using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Verle.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClientCounterpartsReturned : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<long>(
                name: "sales_channel_id",
                table: "clients",
                type: "bigint",
                nullable: true);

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
                name: "ix_clients_name",
                table: "clients",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clients_sales_channel_id",
                table: "clients",
                column: "sales_channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_counterparts_counterpart_id",
                table: "client_counterparts",
                column: "counterpart_id");

            migrationBuilder.AddForeignKey(
                name: "fk_clients_sales_channels_sales_channel_id",
                table: "clients",
                column: "sales_channel_id",
                principalTable: "sales_channels",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clients_sales_channels_sales_channel_id",
                table: "clients");

            migrationBuilder.DropTable(
                name: "client_counterparts");

            migrationBuilder.DropIndex(
                name: "ix_clients_name",
                table: "clients");

            migrationBuilder.DropIndex(
                name: "ix_clients_sales_channel_id",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "sales_channel_id",
                table: "clients");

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
    }
}
