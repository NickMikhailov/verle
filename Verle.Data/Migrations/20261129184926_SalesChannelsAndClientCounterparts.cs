using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Verle.Data.Migrations
{
    /// <inheritdoc />
    public partial class SalesChannelsAndClientCounterparts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clients_client_groups_client_group_id",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "fk_clients_counterparts_id",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "fk_clients_sales_channels_sales_channel_id",
                table: "clients");

            migrationBuilder.DropTable(
                name: "client_groups");

            migrationBuilder.DropIndex(
                name: "ix_clients_client_group_id",
                table: "clients");

            migrationBuilder.DropIndex(
                name: "ix_clients_sales_channel_id",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "client_group_id",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "sales_channel_id",
                table: "clients");

            migrationBuilder.AddColumn<long>(
                name: "parent_id",
                table: "sales_channels",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "clients",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "clients",
                type: "text",
                nullable: false,
                defaultValue: "");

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
                name: "ix_sales_channels_parent_id",
                table: "sales_channels",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_counterparts_counterpart_id",
                table: "client_counterparts",
                column: "counterpart_id");

            migrationBuilder.AddForeignKey(
                name: "fk_sales_channels_sales_channels_parent_id",
                table: "sales_channels",
                column: "parent_id",
                principalTable: "sales_channels",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_sales_channels_sales_channels_parent_id",
                table: "sales_channels");

            migrationBuilder.DropTable(
                name: "client_counterparts");

            migrationBuilder.DropIndex(
                name: "ix_sales_channels_parent_id",
                table: "sales_channels");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "sales_channels");

            migrationBuilder.DropColumn(
                name: "name",
                table: "clients");

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "clients",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<long>(
                name: "client_group_id",
                table: "clients",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "sales_channel_id",
                table: "clients",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "client_groups",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_client_groups", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_clients_client_group_id",
                table: "clients",
                column: "client_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_clients_sales_channel_id",
                table: "clients",
                column: "sales_channel_id");

            migrationBuilder.AddForeignKey(
                name: "fk_clients_client_groups_client_group_id",
                table: "clients",
                column: "client_group_id",
                principalTable: "client_groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clients_counterparts_id",
                table: "clients",
                column: "id",
                principalTable: "counterparts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clients_sales_channels_sales_channel_id",
                table: "clients",
                column: "sales_channel_id",
                principalTable: "sales_channels",
                principalColumn: "id");
        }
    }
}
