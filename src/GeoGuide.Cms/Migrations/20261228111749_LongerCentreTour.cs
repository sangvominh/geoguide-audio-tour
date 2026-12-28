using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class LongerCentreTour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") },
                column: "order_index",
                value: 6);

            migrationBuilder.UpdateData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") },
                column: "order_index",
                value: 2);

            migrationBuilder.InsertData(
                table: "tour_poi_mappings",
                columns: new[] { "poi_id", "tour_id", "order_index" },
                values: new object[,]
                {
                    { new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"), 7 },
                    { new Guid("6e885a0f-7f5e-5873-9063-32bb355f783b"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"), 3 },
                    { new Guid("97076944-e23c-593b-9465-879238695de6"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"), 5 },
                    { new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"), 4 }
                });

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
                column: "description",
                value: "Bảy nơi nổi tiếng ở trung tâm, đi một mạch từ chợ Bến Thành tới Dinh Độc Lập, không phải quay lại.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("6e885a0f-7f5e-5873-9063-32bb355f783b"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("97076944-e23c-593b-9465-879238695de6"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") });

            migrationBuilder.UpdateData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") },
                column: "order_index",
                value: 2);

            migrationBuilder.UpdateData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"), new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501") },
                column: "order_index",
                value: 3);

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
                column: "description",
                value: "Tuyến tham quan nhanh gồm chợ, nhà thờ và bảo tàng ở trung tâm thành phố.");
        }
    }
}
