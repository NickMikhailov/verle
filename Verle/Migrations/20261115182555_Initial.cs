using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Verle.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "brand_groups",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_brand_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "counterpart_groups",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_counterpart_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "counterparts",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id1c = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    inn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_counterparts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "execution_statuses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_execution_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "legal_entities",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    full_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    short_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    inn = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_legal_entities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "nomenclatura_classes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    parent_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_nomenclatura_classes", x => x.id);
                    table.ForeignKey(
                        name: "fk_nomenclatura_classes_nomenclatura_classes_parent_id",
                        column: x => x.parent_id,
                        principalTable: "nomenclatura_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "office_locations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    short_name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_office_locations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "order_statuses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "production_units",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sales_channels",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sales_channels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shifts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "units",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "brands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    brand_group_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_brands", x => x.id);
                    table.ForeignKey(
                        name: "fk_brands_brand_groups_brand_group_id",
                        column: x => x.brand_group_id,
                        principalTable: "brand_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "counterpart_counterpart_group_links",
                columns: table => new
                {
                    counterpart_id = table.Column<long>(type: "bigint", nullable: false),
                    counterpart_group_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_counterpart_counterpart_group_links", x => x.counterpart_id);
                    table.ForeignKey(
                        name: "fk_counterpart_counterpart_group_links_counterpart_groups_coun",
                        column: x => x.counterpart_group_id,
                        principalTable: "counterpart_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_counterpart_counterpart_group_links_counterparts_counterpar",
                        column: x => x.counterpart_id,
                        principalTable: "counterparts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "divisions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    department_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_divisions", x => x.id);
                    table.ForeignKey(
                        name: "fk_divisions_departments_department_id",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "counterpart_group_sales_channel_links",
                columns: table => new
                {
                    counterpart_group_id = table.Column<long>(type: "bigint", nullable: false),
                    sales_channel_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_counterpart_group_sales_channel_links", x => x.counterpart_group_id);
                    table.ForeignKey(
                        name: "fk_counterpart_group_sales_channel_links_counterpart_groups_co",
                        column: x => x.counterpart_group_id,
                        principalTable: "counterpart_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_counterpart_group_sales_channel_links_sales_channels_sales_",
                        column: x => x.sales_channel_id,
                        principalTable: "sales_channels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    equipment_name = table.Column<string>(type: "text", nullable: false),
                    commissioning_date = table.Column<DateOnly>(type: "date", nullable: false),
                    capacity = table.Column<double>(type: "double precision", nullable: false),
                    unit_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_equipments", x => x.id);
                    table.ForeignKey(
                        name: "fk_equipments_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "nomenclaturas",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id1c = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    nomenclatura_class_id = table.Column<long>(type: "bigint", nullable: false),
                    brand_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_nomenclaturas", x => x.id);
                    table.ForeignKey(
                        name: "fk_nomenclaturas_brands_brand_id",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_nomenclaturas_nomenclatura_classes_nomenclatura_class_id",
                        column: x => x.nomenclatura_class_id,
                        principalTable: "nomenclatura_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "positions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    division_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_positions", x => x.id);
                    table.ForeignKey(
                        name: "fk_positions_divisions_division_id",
                        column: x => x.division_id,
                        principalTable: "divisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_orders",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id1c = table.Column<string>(type: "text", nullable: true),
                    order_date = table.Column<DateOnly>(type: "date", nullable: true),
                    nomenclatura_id = table.Column<long>(type: "bigint", nullable: true),
                    shift_id = table.Column<long>(type: "bigint", nullable: true, defaultValue: 1L),
                    equipment_id = table.Column<long>(type: "bigint", nullable: true),
                    comment = table.Column<string>(type: "text", nullable: true),
                    plan = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_production_orders_equipments_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_orders_nomenclaturas_nomenclatura_id",
                        column: x => x.nomenclatura_id,
                        principalTable: "nomenclaturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_orders_order_statuses_status_id",
                        column: x => x.status_id,
                        principalTable: "order_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_orders_shifts_shift_id",
                        column: x => x.shift_id,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_specifications",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomenclatura_id_output = table.Column<long>(type: "bigint", nullable: false),
                    nomenclatura_id_input = table.Column<long>(type: "bigint", nullable: false),
                    quantity_input = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    quantity_output = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_specifications", x => x.id);
                    table.CheckConstraint("CK_productionSpecifications_quantityInput_positive", "quantity_input > 0");
                    table.CheckConstraint("CK_productionSpecifications_quantityOutput_positive", "quantity_output > 0");
                    table.ForeignKey(
                        name: "fk_production_specifications_nomenclaturas_nomenclatura_id_inp",
                        column: x => x.nomenclatura_id_input,
                        principalTable: "nomenclaturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_specifications_nomenclaturas_nomenclatura_id_out",
                        column: x => x.nomenclatura_id_output,
                        principalTable: "nomenclaturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sales",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    counterpart_id = table.Column<long>(type: "bigint", nullable: false),
                    counterpart_id1c = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    counterpart_name1c = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    document = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    nomenclatura_id = table.Column<long>(type: "bigint", nullable: false),
                    nomenclatura_id1c = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nomenclatura_name1c = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    quantity = table.Column<double>(type: "double precision", nullable: false),
                    revenue = table.Column<double>(type: "double precision", nullable: false),
                    cost = table.Column<double>(type: "double precision", nullable: false),
                    gross_profit = table.Column<double>(type: "double precision", nullable: false),
                    margin = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sales", x => x.id);
                    table.ForeignKey(
                        name: "fk_sales_counterparts_counterpart_id",
                        column: x => x.counterpart_id,
                        principalTable: "counterparts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_sales_nomenclaturas_nomenclatura_id",
                        column: x => x.nomenclatura_id,
                        principalTable: "nomenclaturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    surname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    patronymic = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    hire_date = table.Column<DateOnly>(type: "date", nullable: false),
                    position_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employees", x => x.id);
                    table.ForeignKey(
                        name: "fk_employees_positions_position_id",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_order_execution_events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    order_id = table.Column<long>(type: "bigint", nullable: false),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    execution_status_id = table.Column<long>(type: "bigint", nullable: false),
                    comment = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_order_execution_events", x => x.id);
                    table.ForeignKey(
                        name: "fk_production_order_execution_events_execution_statuses_execut",
                        column: x => x.execution_status_id,
                        principalTable: "execution_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_order_execution_events_production_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "production_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_order_executions",
                columns: table => new
                {
                    order_id = table.Column<long>(type: "bigint", nullable: false),
                    actual = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                    comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_order_executions", x => x.order_id);
                    table.ForeignKey(
                        name: "fk_production_order_executions_production_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "production_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "execution_statuses",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1L, "InProgress", "В работе" },
                    { 2L, "Downtime", "Простой" },
                    { 3L, "Finished", "Выполнение завершено" }
                });

            migrationBuilder.InsertData(
                table: "production_units",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1L, "Обжарка" },
                    { 2L, "Фасовка зерна (ручка)" },
                    { 3L, "Фасовка зерна (СИА)" },
                    { 4L, "ПФ капсулы" },
                    { 5L, "ПФ Дрипы" },
                    { 6L, "Сборка ГП" }
                });

            migrationBuilder.InsertData(
                table: "shifts",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1L, "день" },
                    { 2L, "ночь" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_brands_brand_group_id",
                table: "brands",
                column: "brand_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_counterpart_counterpart_group_links_counterpart_group_id",
                table: "counterpart_counterpart_group_links",
                column: "counterpart_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_counterpart_group_sales_channel_links_sales_channel_id",
                table: "counterpart_group_sales_channel_links",
                column: "sales_channel_id");

            migrationBuilder.CreateIndex(
                name: "ux_counterpart_id1c",
                table: "counterparts",
                column: "id1c",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Division_DepartmentId_Name",
                table: "divisions",
                columns: new[] { "department_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_employees_position_id",
                table: "employees",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "ix_equipments_unit_id",
                table: "equipments",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_execution_statuses_code",
                table: "execution_statuses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_nomenclatura_classes_parent_id",
                table: "nomenclatura_classes",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_nomenclaturas_brand_id",
                table: "nomenclaturas",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "ix_nomenclaturas_nomenclatura_class_id",
                table: "nomenclaturas",
                column: "nomenclatura_class_id");

            migrationBuilder.CreateIndex(
                name: "ux_nomenclatura_id1c",
                table: "nomenclaturas",
                column: "id1c",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_order_statuses_name",
                table: "order_statuses",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Position_DivisionId_Name",
                table: "positions",
                columns: new[] { "division_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_executionEvent_orderId_id",
                table: "production_order_execution_events",
                columns: new[] { "order_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_production_order_execution_events_execution_status_id",
                table: "production_order_execution_events",
                column: "execution_status_id");

            migrationBuilder.CreateIndex(
                name: "ix_production_orders_equipment_id",
                table: "production_orders",
                column: "equipment_id");

            migrationBuilder.CreateIndex(
                name: "ix_production_orders_nomenclatura_id",
                table: "production_orders",
                column: "nomenclatura_id");

            migrationBuilder.CreateIndex(
                name: "ix_production_orders_shift_id",
                table: "production_orders",
                column: "shift_id");

            migrationBuilder.CreateIndex(
                name: "ix_production_orders_status_id",
                table: "production_orders",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "UX_DripSemiproductOrders_id1C",
                table: "production_orders",
                column: "id1c",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_productionSpecifications_nomenclaturaIdInput",
                table: "production_specifications",
                column: "nomenclatura_id_input");

            migrationBuilder.CreateIndex(
                name: "IX_productionSpecifications_nomenclaturaIdOutput",
                table: "production_specifications",
                column: "nomenclatura_id_output");

            migrationBuilder.CreateIndex(
                name: "UX_productionUnits_name",
                table: "production_units",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_sales_counterpart_id",
                table: "sales",
                column: "counterpart_id");

            migrationBuilder.CreateIndex(
                name: "ix_sales_date",
                table: "sales",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "ix_sales_nomenclatura_id",
                table: "sales",
                column: "nomenclatura_id");

            migrationBuilder.CreateIndex(
                name: "UX_sales_counterpartId1C_document_nomenclaturaId1C",
                table: "sales",
                columns: new[] { "counterpart_id1c", "document", "nomenclatura_id1c" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "counterpart_counterpart_group_links");

            migrationBuilder.DropTable(
                name: "counterpart_group_sales_channel_links");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "legal_entities");

            migrationBuilder.DropTable(
                name: "office_locations");

            migrationBuilder.DropTable(
                name: "production_order_execution_events");

            migrationBuilder.DropTable(
                name: "production_order_executions");

            migrationBuilder.DropTable(
                name: "production_specifications");

            migrationBuilder.DropTable(
                name: "production_units");

            migrationBuilder.DropTable(
                name: "sales");

            migrationBuilder.DropTable(
                name: "counterpart_groups");

            migrationBuilder.DropTable(
                name: "sales_channels");

            migrationBuilder.DropTable(
                name: "positions");

            migrationBuilder.DropTable(
                name: "execution_statuses");

            migrationBuilder.DropTable(
                name: "production_orders");

            migrationBuilder.DropTable(
                name: "counterparts");

            migrationBuilder.DropTable(
                name: "divisions");

            migrationBuilder.DropTable(
                name: "equipments");

            migrationBuilder.DropTable(
                name: "nomenclaturas");

            migrationBuilder.DropTable(
                name: "order_statuses");

            migrationBuilder.DropTable(
                name: "shifts");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "units");

            migrationBuilder.DropTable(
                name: "brands");

            migrationBuilder.DropTable(
                name: "nomenclatura_classes");

            migrationBuilder.DropTable(
                name: "brand_groups");
        }
    }
}
