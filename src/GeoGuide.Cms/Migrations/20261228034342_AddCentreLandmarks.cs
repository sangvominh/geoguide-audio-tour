using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class AddCentreLandmarks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "pois",
                columns: new[] { "id", "approval_status", "category_key", "category_label", "cooldown_minutes", "created_at", "description", "image_url", "is_active", "is_deleted", "latitude", "longitude", "map_url", "name", "priority", "review_note", "tenant_id", "trigger_radius_meters", "updated_at" },
                values: new object[,]
                {
                    { new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), 1, "attraction", "Tham quan", 15, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Dinh thự do kiến trúc sư Ngô Viết Thụ thiết kế, nơi chiến tranh kết thúc ngày 30 tháng 4 năm 1975.", null, true, false, 10.777035, 106.695488, null, "Dinh Độc Lập", 6, null, null, 170, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("97076944-e23c-593b-9465-879238695de6"), 1, "attraction", "Tham quan", 15, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tòa bưu điện xây cuối thế kỷ 19, vẫn đang phục vụ người gửi thư.", null, true, false, 10.779956, 106.69999199999999, null, "Bưu điện Trung tâm Sài Gòn", 5, null, null, 45, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), 1, "attraction", "Tham quan", 15, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nhà hát khánh thành năm 1900 ở Công trường Lam Sơn, từng là trụ sở Quốc hội.", null, true, false, 10.776744000000001, 106.703249, null, "Nhà hát Thành phố", 7, null, null, 60, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "poi_audios",
                columns: new[] { "id", "audio_url", "content_type", "created_at", "is_deleted", "language_code", "poi_id", "tts_content", "updated_at" },
                values: new object[,]
                {
                    { new Guid("06316341-f9b1-5b9c-968f-f3ce3e11a320"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), "Bạn đang ở trước Nhà hát Thành phố, khánh thành tháng 1 năm 1900. Từ giữa những năm 1950, nơi đây không còn biểu diễn mà trở thành trụ sở Quốc hội, rồi Hạ nghị viện của Việt Nam Cộng hòa. Sau khi đất nước thống nhất, tòa nhà trở lại làm nhà hát. Mặt tiền từng bị bỏ bớt hoa văn vì bị chê là rườm rà, rồi được phục hồi một phần vào năm 1998, dịp Sài Gòn tròn 300 năm.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("07750a6b-69f6-56c3-8b5b-7b0c1aa53ca0"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), "You are in front of the Municipal Theatre, also called the Saigon Opera House, which opened in January 1900. From the mid 1950s there were no shows here: the building housed the National Assembly, and later the Lower House, of the Republic of Vietnam. After reunification it became a theatre again. Some of the decoration on its front was once removed because people found it too ornate. Part of it was restored in 1998, when Saigon turned 300.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("525dd446-cff7-505b-b739-53e8fed2546b"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("97076944-e23c-593b-9465-879238695de6"), "Bạn đang ở trước Bưu điện Trung tâm Sài Gòn, được xây từ năm 1886 đến năm 1891 theo thiết kế của kiến trúc sư Alfred Foulhoux. Trên tường ngoài có những tấm biển ghi tên các nhà khoa học như Morse, Volta, Ohm và Faraday. Bước vào trong, bạn sẽ thấy hai tấm bản đồ lớn vẽ năm 1892: một tấm là các đường dây điện báo ở miền Nam Việt Nam và Campuchia, tấm kia là Sài Gòn và vùng phụ cận.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("5ed46aa0-8b7c-5c1f-abfe-71141d5f07c8"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "In front of you is the Independence Palace, designed by the architect Ngo Viet Thu. Work began on the first of July 1962, and the palace opened on the thirty-first of October 1966, on the site of the French-built Norodom Palace. Seen from above, it has the shape of a Chinese character that means good fortune. The stone screen around the second floor imitates joints of bamboo. At noon on the thirtieth of April 1975, tanks broke through the gates, marking the end of the war.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("f4d81550-d2b6-51e8-8396-1252811e74ec"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "Trước mặt bạn là Dinh Độc Lập, do kiến trúc sư Ngô Viết Thụ thiết kế. Công trình khởi công ngày 1 tháng 7 năm 1962 và khánh thành ngày 31 tháng 10 năm 1966, trên nền dinh Norodom cũ của người Pháp. Nhìn từ trên cao, dinh có hình chữ Cát, nghĩa là may mắn. Bức rèm đá quanh tầng hai mô phỏng những đốt trúc. Trưa ngày 30 tháng 4 năm 1975, xe tăng húc đổ cổng dinh, đánh dấu chiến tranh kết thúc.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("fb36f7fc-0a80-5f73-b4b2-09538af7de83"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("97076944-e23c-593b-9465-879238695de6"), "You are in front of the Saigon Central Post Office, built between 1886 and 1891 to a design by the architect Alfred Foulhoux. Plaques on the outside wall name scientists such as Morse, Volta, Ohm and Faraday. Step inside to see two large maps painted in 1892: one shows the telegraph lines of southern Vietnam and Cambodia, the other shows Saigon and its surroundings.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("06316341-f9b1-5b9c-968f-f3ce3e11a320"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("07750a6b-69f6-56c3-8b5b-7b0c1aa53ca0"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("525dd446-cff7-505b-b739-53e8fed2546b"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("5ed46aa0-8b7c-5c1f-abfe-71141d5f07c8"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("f4d81550-d2b6-51e8-8396-1252811e74ec"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("fb36f7fc-0a80-5f73-b4b2-09538af7de83"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("97076944-e23c-593b-9465-879238695de6"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"));
        }
    }
}
