using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class RadiusReachesTheStreet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140"),
                column: "trigger_radius_meters",
                value: 80);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("22d6e1db-38c1-5f3e-9541-1cdf679c0556"),
                column: "trigger_radius_meters",
                value: 70);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("2d1b290b-5f20-5847-a970-45b071046a5d"),
                column: "trigger_radius_meters",
                value: 70);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("3a8003f7-ba71-5fdb-87f8-72583d1a0080"),
                column: "trigger_radius_meters",
                value: 65);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3"),
                column: "trigger_radius_meters",
                value: 50);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("4ef3047a-0b7f-5747-afcb-b45894bc1dc3"),
                column: "trigger_radius_meters",
                value: 60);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("64a399fa-f9e3-595e-93df-4779068cba44"),
                column: "trigger_radius_meters",
                value: 45);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7655b46e-588f-5bed-bd36-60519a6e4a39"),
                column: "trigger_radius_meters",
                value: 60);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("8c48941c-5dd9-55ab-a896-62de678c4967"),
                column: "trigger_radius_meters",
                value: 165);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("97076944-e23c-593b-9465-879238695de6"),
                column: "trigger_radius_meters",
                value: 75);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a406bbbb-c440-5f35-a6d9-af518425321e"),
                column: "trigger_radius_meters",
                value: 75);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c377114c-d00f-53b6-96ec-6f744326e078"),
                column: "trigger_radius_meters",
                value: 60);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("df4602d3-e78b-5782-9989-7790e997320b"),
                column: "trigger_radius_meters",
                value: 70);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("e85cdd6b-d177-5ad7-9702-0cb2ad31633b"),
                column: "trigger_radius_meters",
                value: 50);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("edc288ca-a186-5d0e-8d75-7bbe01bbe825"),
                column: "trigger_radius_meters",
                value: 120);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140"),
                column: "trigger_radius_meters",
                value: 50);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("22d6e1db-38c1-5f3e-9541-1cdf679c0556"),
                column: "trigger_radius_meters",
                value: 45);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("2d1b290b-5f20-5847-a970-45b071046a5d"),
                column: "trigger_radius_meters",
                value: 50);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("3a8003f7-ba71-5fdb-87f8-72583d1a0080"),
                column: "trigger_radius_meters",
                value: 55);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3"),
                column: "trigger_radius_meters",
                value: 35);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("4ef3047a-0b7f-5747-afcb-b45894bc1dc3"),
                column: "trigger_radius_meters",
                value: 50);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("64a399fa-f9e3-595e-93df-4779068cba44"),
                column: "trigger_radius_meters",
                value: 35);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7655b46e-588f-5bed-bd36-60519a6e4a39"),
                column: "trigger_radius_meters",
                value: 45);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("8c48941c-5dd9-55ab-a896-62de678c4967"),
                column: "trigger_radius_meters",
                value: 120);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("97076944-e23c-593b-9465-879238695de6"),
                column: "trigger_radius_meters",
                value: 45);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a406bbbb-c440-5f35-a6d9-af518425321e"),
                column: "trigger_radius_meters",
                value: 60);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c377114c-d00f-53b6-96ec-6f744326e078"),
                column: "trigger_radius_meters",
                value: 45);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("df4602d3-e78b-5782-9989-7790e997320b"),
                column: "trigger_radius_meters",
                value: 55);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("e85cdd6b-d177-5ad7-9702-0cb2ad31633b"),
                column: "trigger_radius_meters",
                value: 40);

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("edc288ca-a186-5d0e-8d75-7bbe01bbe825"),
                column: "trigger_radius_meters",
                value: 80);
        }
    }
}
