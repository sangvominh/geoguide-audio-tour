using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class AddStoriesAndSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "sources",
                table: "pois",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.CreateTable(
                name: "poi_stories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    poi_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_index = table.Column<int>(type: "integer", nullable: false),
                    texts = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    sources = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poi_stories", x => x.id);
                    table.ForeignKey(
                        name: "FK_poi_stories_pois_poi_id",
                        column: x => x.poi_id,
                        principalTable: "pois",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("97076944-e23c-593b-9465-879238695de6"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
                column: "sources",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"),
                column: "sources",
                value: "[]");

            migrationBuilder.CreateIndex(
                name: "IX_poi_stories_poi_id",
                table: "poi_stories",
                column: "poi_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "poi_stories");

            migrationBuilder.DropColumn(
                name: "sources",
                table: "pois");
        }
    }
}
