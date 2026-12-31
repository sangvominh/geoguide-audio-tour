using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class FourMoreTours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "tours",
                columns: new[] { "id", "created_at", "description", "is_active", "is_deleted", "name", "thumbnail_url", "updated_at" },
                values: new object[,]
                {
                    { new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), new DateTimeOffset(new DateTime(2026, 12, 31, 1, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Từ mái nhà trong bức ảnh trực thăng năm 1975, qua những khách sạn phóng viên từng lui tới, rồi xuôi đường Đồng Khởi ra bờ sông.", true, false, "Phóng viên và khách sạn xưa", "", new DateTimeOffset(new DateTime(2026, 12, 31, 1, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"), new DateTimeOffset(new DateTime(2026, 12, 31, 3, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nhà thờ màu hồng, hồ nước giữa vòng xoay, bảo tàng về chiến tranh và ngôi chùa có tháp chuông 32 mét.", true, false, "Từ Tân Định tới chùa Xá Lợi", "", new DateTimeOffset(new DateTime(2026, 12, 31, 3, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"), new DateTimeOffset(new DateTime(2026, 12, 31, 2, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Từ chùa Bà Thiên Hậu qua nhà thờ Cha Tam tới chợ Bình Tây, ba nơi của Chợ Lớn.", true, false, "Dạo Chợ Lớn", "", new DateTimeOffset(new DateTime(2026, 12, 31, 2, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("f32b2742-b465-5334-9100-2cb88226e837"), new DateTimeOffset(new DateTime(2026, 12, 31, 4, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thảo Cầm Viên, Bảo tàng Lịch sử ngay bên cạnh, rồi chùa Ngọc Hoàng.", true, false, "Từ Thảo Cầm Viên tới chùa Ngọc Hoàng", "", new DateTimeOffset(new DateTime(2026, 12, 31, 4, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tour_poi_mappings",
                columns: new[] { "poi_id", "tour_id", "order_index" },
                values: new object[,]
                {
                    { new Guid("3933356b-12be-5f20-81bc-773dd38408f1"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), 3 },
                    { new Guid("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), 4 },
                    { new Guid("4ef3047a-0b7f-5747-afcb-b45894bc1dc3"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), 5 },
                    { new Guid("6b73c26e-389f-5854-9058-e237a902bd7a"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), 1 },
                    { new Guid("c377114c-d00f-53b6-96ec-6f744326e078"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"), 2 },
                    { new Guid("2d1b290b-5f20-5847-a970-45b071046a5d"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"), 1 },
                    { new Guid("7655b46e-588f-5bed-bd36-60519a6e4a39"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"), 4 },
                    { new Guid("b14350c2-9d7a-59a0-badd-a8551735b4cc"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"), 2 },
                    { new Guid("bf3b357d-ae29-583a-a46e-225bb863b27d"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"), 3 },
                    { new Guid("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"), 2 },
                    { new Guid("c854d2ce-2a97-5ffb-a97b-26c6c3fba913"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"), 3 },
                    { new Guid("e85cdd6b-d177-5ad7-9702-0cb2ad31633b"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"), 1 },
                    { new Guid("22d6e1db-38c1-5f3e-9541-1cdf679c0556"), new Guid("f32b2742-b465-5334-9100-2cb88226e837"), 3 },
                    { new Guid("8c48941c-5dd9-55ab-a896-62de678c4967"), new Guid("f32b2742-b465-5334-9100-2cb88226e837"), 1 },
                    { new Guid("a406bbbb-c440-5f35-a6d9-af518425321e"), new Guid("f32b2742-b465-5334-9100-2cb88226e837"), 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("3933356b-12be-5f20-81bc-773dd38408f1"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("4ef3047a-0b7f-5747-afcb-b45894bc1dc3"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("6b73c26e-389f-5854-9058-e237a902bd7a"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("c377114c-d00f-53b6-96ec-6f744326e078"), new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("2d1b290b-5f20-5847-a970-45b071046a5d"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("7655b46e-588f-5bed-bd36-60519a6e4a39"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("b14350c2-9d7a-59a0-badd-a8551735b4cc"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("bf3b357d-ae29-583a-a46e-225bb863b27d"), new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("c854d2ce-2a97-5ffb-a97b-26c6c3fba913"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("e85cdd6b-d177-5ad7-9702-0cb2ad31633b"), new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("22d6e1db-38c1-5f3e-9541-1cdf679c0556"), new Guid("f32b2742-b465-5334-9100-2cb88226e837") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("8c48941c-5dd9-55ab-a896-62de678c4967"), new Guid("f32b2742-b465-5334-9100-2cb88226e837") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("a406bbbb-c440-5f35-a6d9-af518425321e"), new Guid("f32b2742-b465-5334-9100-2cb88226e837") });

            migrationBuilder.DeleteData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"));

            migrationBuilder.DeleteData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("6a2b9593-b19a-5a4a-bfd9-31b286de494e"));

            migrationBuilder.DeleteData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"));

            migrationBuilder.DeleteData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("f32b2742-b465-5334-9100-2cb88226e837"));
        }
    }
}
