using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flatily.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnersAndProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "owners",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    ico = table.Column<string>(type: "text", nullable: true),
                    dic = table.Column<string>(type: "text", nullable: true),
                    address_street = table.Column<string>(type: "text", nullable: true),
                    address_number = table.Column<string>(type: "text", nullable: true),
                    address_city = table.Column<string>(type: "text", nullable: true),
                    address_postal_code = table.Column<string>(type: "text", nullable: true),
                    address_country = table.Column<string>(type: "text", nullable: false, defaultValue: "SK"),
                    email = table.Column<string>(type: "text", nullable: true),
                    phone = table.Column<string>(type: "text", nullable: true),
                    note = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_owners", x => x.id);
                    table.CheckConstraint("ck_owners_kind", "kind in ('person', 'company')");
                    table.ForeignKey(
                        name: "fk_owners_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "properties",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    building_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    address_street = table.Column<string>(type: "text", nullable: true),
                    address_number = table.Column<string>(type: "text", nullable: true),
                    address_city = table.Column<string>(type: "text", nullable: true),
                    address_postal_code = table.Column<string>(type: "text", nullable: true),
                    address_country = table.Column<string>(type: "text", nullable: true),
                    unit_number = table.Column<string>(type: "text", nullable: true),
                    floor_number = table.Column<short>(type: "smallint", nullable: true),
                    area_m2 = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                    rooms = table.Column<short>(type: "smallint", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "available"),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purchase_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    current_value = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    offered_rent = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    offered_deposit = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    estimated_monthly_costs = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    features = table.Column<List<string>>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    note = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_properties", x => x.id);
                    table.CheckConstraint("ck_properties_address", "kind = 'building' or address_street is null");
                    table.CheckConstraint("ck_properties_area_m2", "area_m2 >= 0");
                    table.CheckConstraint("ck_properties_building_id", "kind <> 'building' or building_id = id");
                    table.CheckConstraint("ck_properties_current_value", "current_value >= 0");
                    table.CheckConstraint("ck_properties_estimated_monthly_costs", "estimated_monthly_costs >= 0");
                    table.CheckConstraint("ck_properties_kind", "kind in ('building', 'floor', 'unit')");
                    table.CheckConstraint("ck_properties_offered_deposit", "offered_deposit >= 0");
                    table.CheckConstraint("ck_properties_offered_rent", "offered_rent >= 0");
                    table.CheckConstraint("ck_properties_parent_id", "(kind = 'building') = (parent_id is null)");
                    table.CheckConstraint("ck_properties_purchase_price", "purchase_price >= 0");
                    table.CheckConstraint("ck_properties_rooms", "rooms >= 0");
                    table.CheckConstraint("ck_properties_status", "status in ('available', 'reserved', 'renovation', 'out_of_service', 'sold')");
                    table.CheckConstraint("ck_properties_type", "type in ('apartment', 'house', 'office', 'retail')");
                    table.ForeignKey(
                        name: "fk_properties_owners_owner_id",
                        column: x => x.owner_id,
                        principalTable: "owners",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_properties_properties_building_id",
                        column: x => x.building_id,
                        principalTable: "properties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_properties_properties_parent_id",
                        column: x => x.parent_id,
                        principalTable: "properties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_properties_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_owners_user_id",
                table: "owners",
                column: "user_id",
                filter: "deleted_at is null");

            migrationBuilder.CreateIndex(
                name: "ix_properties_building_id",
                table: "properties",
                column: "building_id");

            migrationBuilder.CreateIndex(
                name: "ix_properties_owner_id",
                table: "properties",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "ix_properties_parent_id",
                table: "properties",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_properties_user_id",
                table: "properties",
                column: "user_id",
                filter: "deleted_at is null");

            // EF does not know about RLS, so every new table must enable it here.
            migrationBuilder.Sql("alter table owners enable row level security;");
            migrationBuilder.Sql("alter table properties enable row level security;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "properties");

            migrationBuilder.DropTable(
                name: "owners");
        }
    }
}
