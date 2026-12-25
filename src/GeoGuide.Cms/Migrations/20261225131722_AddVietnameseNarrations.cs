using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class AddVietnameseNarrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "map_url",
                table: "pois",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "pois",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("04fb45c2-dc26-476c-bcb9-b9695f0271da"),
                columns: new[] { "created_at", "tts_content", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bạn đang ở gần quán Ốc Vĩnh Khánh 198. Quán mở cửa buổi tối, phục vụ các món ốc nướng, hấp và xào. Đây là điểm dừng chân đầu tiên của tuyến ẩm thực, với hải sản bình dân và không khí nhộn nhịp về đêm.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0f7fb649-d0ba-4bb7-9c05-d5db40cbdf01"),
                columns: new[] { "audio_url", "content_type", "created_at", "tts_content", "updated_at" },
                values: new object[] { null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bạn đang ở gần Chợ Bến Thành, một trong những biểu tượng của Thành phố Hồ Chí Minh. Ngôi chợ hiện nay được khánh thành năm 1914, với tháp đồng hồ ở cửa Nam quen thuộc với nhiều thế hệ người Sài Gòn. Bên trong có hàng trăm gian hàng bán vải, đồ lưu niệm, trái cây và các món ăn địa phương.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("4ebc7203-0ca9-4312-b8f8-6f49169417e1"),
                columns: new[] { "created_at", "tts_content", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "You are near Ben Thanh Market, one of the best-known symbols of Ho Chi Minh City. The present building opened in 1914, and the clock tower above its south gate is a familiar landmark. Inside, hundreds of stalls sell fabric, souvenirs, fruit and local food.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("5b5b6512-88af-4d0b-9f7b-85f3587b3d9e"),
                columns: new[] { "audio_url", "content_type", "created_at", "tts_content", "updated_at" },
                values: new object[] { null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Trước mặt bạn là Nhà thờ Đức Bà Sài Gòn, được xây dựng từ năm 1877 đến năm 1880. Gạch đỏ ở mặt ngoài được đưa từ Pháp sang. Hai tháp chuông được xây thêm vào năm 1895, tạo nên dáng vẻ của nhà thờ như ngày nay.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "poi_audios",
                columns: new[] { "id", "audio_url", "content_type", "created_at", "is_deleted", "language_code", "poi_id", "tts_content", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0dd0dbd8-6e37-589d-8de8-ff44b21b5c78"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("99d5b24a-8ef9-48cf-ad63-c4b5107f8b25"), "Bạn đang ở gần hàng Phá Lấu Hẻm 99. Phá lấu là món lòng được hầm với nước dừa và gia vị, thường ăn cùng bánh mì hoặc mì gói. Đây là món ăn đường phố quen thuộc của người Sài Gòn.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("26946e03-63ac-5ae2-b62c-d17d6d0c6ddc"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("daeb6942-24d9-4d7e-89ec-b4836afefdae"), "Gần bạn là xe Bánh Tráng Nướng KTX. Bánh tráng được nướng giòn trên bếp than với trứng, hành lá và tôm khô, theo phong cách Đà Lạt.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("2973c7e0-b4c0-5afd-bd43-03b557731fd1"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("99d5b24a-8ef9-48cf-ad63-c4b5107f8b25"), "You are near Pha Lau Hem 99. Pha lau is offal stewed in coconut water and spices, usually eaten with bread or instant noodles. It is a classic Saigon street dish.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("2fbabf3d-f712-539d-85cd-ffdc1d48ee35"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8"), "Nearby is Mi Tron Pho Dem, serving mixed noodles and wontons. The chewy noodles are tossed in a rich sauce with minced pork and greens.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("33902141-f3f8-5eb8-9b97-81cdf2e0e34e"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("15fc7351-ee99-461d-8c56-8f7e181b5ee1"), "Nearby is Bo La Lot Co Lan. Minced beef is wrapped in betel leaves and grilled over charcoal, then eaten with rice paper, fresh herbs and fermented fish sauce. It is a good choice for dinner with friends.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("4375e917-21b4-5094-9c40-19f41989572a"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("c2bfa8d1-331d-4a6d-809f-01c1b248699c"), "You are near Bun Thai Hai San Co May. Its noodle soup has a hot and sour broth with shrimp, squid and fresh vegetables. If you do not eat spicy food, ask for less chilli.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"), "You are at Tao Dan Park, one of the largest green spaces in the city centre. In the morning, many locals come here to walk, exercise and drink coffee under the tall old trees.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("5b003e53-609b-5391-85ea-09e5c1357893"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("31ab5dfa-4db0-4f37-b280-d82d01f5c34c"), "Gần bạn là quầy Kem Cuộn Đêm Sài Gòn. Kem được cán mỏng trên mặt đá lạnh rồi cuộn lại ngay trước mắt bạn, rất hợp để kết thúc buổi tối.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("6e11295d-94e7-516a-a5c2-d446bfb4937b"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13"), "Bạn đang ở gần Trà Chanh Sinh Viên 99, quán nước và đồ ăn vặt được các bạn trẻ yêu thích. Một ly trà chanh mát lạnh là lựa chọn hợp lý để nghỉ chân trước khi đi tiếp.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("83db5f26-e51a-5dc7-b289-e177badb9785"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("ba80c3f5-fbbf-4586-b70c-55f70b2787de"), "Close to you is Nuong Da Toi 24h, a night-time grill cart. Try the meat skewers, octopus and grilled vegetables with green chilli salt.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("8a88b73b-908f-516b-ab60-fe80223f1e15"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("ba80c3f5-fbbf-4586-b70c-55f70b2787de"), "Gần bạn là xe đồ nướng Nướng Dạ Tối 24h. Bạn có thể thử thịt xiên, bạch tuộc và rau củ nướng, chấm cùng muối ớt xanh.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("9173b7b9-9537-536f-bb4d-8dcc0866e0d0"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"), "Bạn đang ở Công viên Tao Đàn, một trong những khoảng xanh lớn ở trung tâm thành phố. Buổi sáng, nhiều người dân đến đây đi bộ, tập thể dục và uống cà phê dưới những hàng cây cổ thụ.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("9934b416-bd00-5240-91c7-a81ec925462c"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("daeb6942-24d9-4d7e-89ec-b4836afefdae"), "Nearby is Banh Trang Nuong KTX, a cart selling grilled rice paper in the style of Da Lat, topped with egg, spring onion and dried shrimp.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("9afaf766-4152-552c-86cc-1abb6ed67bd3"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("a4134f4e-0e41-447d-b791-403743213e0d"), "Bạn đang ở gần quán Cháo Sườn Đêm Phú Định. Cháo được nấu mịn, ăn cùng sườn non và quẩy giòn. Quán mở từ sớm và bán đến khuya, quen thuộc với người dân trong khu vực.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("a2bf9d8c-75cb-54a6-a951-5dba67aaaea1"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("15fc7351-ee99-461d-8c56-8f7e181b5ee1"), "Gần bạn là quán Bò Lá Lốt Cô Lan. Thịt bò được cuốn trong lá lốt rồi nướng trên than hồng, ăn kèm bánh tráng, rau sống và mắm nêm. Quán thích hợp cho nhóm bạn đi ăn tối.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("b5c13228-5b1b-5ae6-a6cf-5a4210c0c305"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"), "Đây là Bảo tàng Thành phố Hồ Chí Minh. Tòa nhà được xây vào cuối thế kỷ mười chín và từng được gọi là Dinh Gia Long. Ngày nay, bảo tàng giới thiệu lịch sử, văn hóa và quá trình phát triển của thành phố.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("c19048a2-9e51-528f-8521-e270d891cda1"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"), "This is the Ho Chi Minh City Museum. The building dates from the late nineteenth century and was once known as Gia Long Palace. Today the museum presents the history, culture and growth of the city.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("c9d395df-f76d-59ef-b2a8-1d5faebc6cd8"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13"), "You are near Tra Chanh Sinh Vien 99, a drinks and snacks shop popular with young people. A cold lemon tea is a good way to rest before you walk on.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("cbb640de-0ae4-5a30-8484-6cc0f6ca320d"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("c2bfa8d1-331d-4a6d-809f-01c1b248699c"), "Bạn đang ở gần quán Bún Thái Hải Sản Cô Mây. Tô bún có nước dùng chua cay, ăn cùng tôm, mực và rau tươi. Nếu không quen ăn cay, bạn nhớ dặn quán giảm ớt nhé.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("d645a2ca-cb62-5c9c-b4c1-af250b6b1586"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("a4134f4e-0e41-447d-b791-403743213e0d"), "You are near Chao Suon Dem Phu Dinh. The rice porridge is smooth and served with tender pork ribs and crispy dough sticks. It opens early, closes late, and is well known to people in the area.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("d88b8c85-0005-5a80-8578-c39efe5e06fd"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("347dca58-717a-44cc-a470-0d12d2f039d1"), "You are near Oc Vinh Khanh 198, an evening restaurant serving grilled, steamed and stir-fried snails. It is the first stop of the food walk, known for affordable seafood and a lively night-time atmosphere.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dba2860f-bfcb-50be-9426-eef33891136a"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), "In front of you is the Notre-Dame Cathedral of Saigon, built between 1877 and 1880. The red bricks of its facade were brought from France. The two bell towers were added in 1895, giving the cathedral the shape you see today.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dbdb5535-cb17-537d-9d03-defd02768310"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8"), "Gần bạn là quán Mì Trộn Phố Đêm, bán mì trộn và hoành thánh. Sợi mì dai được trộn với nước sốt đậm đà, ăn kèm thịt băm và rau xanh.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("eecec807-e0bd-55bc-8dde-30420cba6080"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("31ab5dfa-4db0-4f37-b280-d82d01f5c34c"), "Nearby is Kem Cuon Dem Sai Gon. The ice cream is spread thin on a frozen plate and rolled up in front of you, a sweet way to end the evening.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("15fc7351-ee99-461d-8c56-8f7e181b5ee1"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Ẩm thực", "Quán bò lá lốt và đồ nướng vỉ than, thích hợp cho nhóm bạn đi ăn tối.", null, null, "Bò Lá Lốt Cô Lan" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("31ab5dfa-4db0-4f37-b280-d82d01f5c34c"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Tráng miệng", "Quầy kem cuộn và món tráng miệng cho khách sau bữa tối.", null, null, "Kem Cuộn Đêm Sài Gòn" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("347dca58-717a-44cc-a470-0d12d2f039d1"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Ẩm thực", "Quán ốc mở cửa buổi tối, phục vụ các món ốc nướng, hấp và xào.", null, null, "Ốc Vĩnh Khánh 198" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
                columns: new[] { "description", "map_url", "name" },
                values: new object[] { "Nhà thờ Đức Bà Sài Gòn với kiến trúc Pháp tiêu biểu.", null, "Nhà thờ Đức Bà" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"),
                columns: new[] { "category_label", "description", "map_url", "name" },
                values: new object[] { "Công viên", "Công viên xanh phù hợp cho đi bộ và thư giãn.", null, "Công viên Tao Đàn" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Đặc sản", "Quán mì trộn và hoành thánh.", null, null, "Mì Trộn Phố Đêm" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("99d5b24a-8ef9-48cf-ad63-c4b5107f8b25"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Đặc sản", "Hàng phá lấu mang phong vị đường phố.", null, null, "Phá Lấu Hẻm 99" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
                columns: new[] { "description", "map_url", "name" },
                values: new object[] { "Khu chợ nổi tiếng ở trung tâm Thành phố Hồ Chí Minh.", null, "Chợ Bến Thành" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a4134f4e-0e41-447d-b791-403743213e0d"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Món nước", "Quán cháo sườn mở từ sớm và bán đến khuya.", null, null, "Cháo Sườn Đêm Phú Định" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
                columns: new[] { "category_label", "description", "map_url", "name" },
                values: new object[] { "Bảo tàng", "Bảo tàng giới thiệu lịch sử và văn hóa thành phố.", null, "Bảo tàng Thành phố Hồ Chí Minh" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("ba80c3f5-fbbf-4586-b70c-55f70b2787de"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Đồ nướng", "Xe đồ nướng ban đêm với thịt xiên, bạch tuộc và rau củ.", null, null, "Nướng Dạ Tối 24h" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c2bfa8d1-331d-4a6d-809f-01c1b248699c"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Món nước", "Quán bún Thái hải sản vị chua cay.", null, null, "Bún Thái Hải Sản Cô Mây" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("daeb6942-24d9-4d7e-89ec-b4836afefdae"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Ăn vặt", "Xe bánh tráng nướng phong cách Đà Lạt.", null, null, "Bánh Tráng Nướng KTX" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Ăn vặt", "Quán nước và đồ ăn vặt được các bạn trẻ quanh khu vực yêu thích.", null, null, "Trà Chanh Sinh Viên 99" });

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
                columns: new[] { "description", "name" },
                values: new object[] { "Tuyến tham quan nhanh gồm chợ, nhà thờ và bảo tàng ở trung tâm thành phố.", "Điểm đến trung tâm Sài Gòn" });

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
                columns: new[] { "description", "name" },
                values: new object[] { "Tuyến ẩm thực buổi tối ở khu Vĩnh Khánh.", "Phố ẩm thực Vĩnh Khánh" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0dd0dbd8-6e37-589d-8de8-ff44b21b5c78"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("26946e03-63ac-5ae2-b62c-d17d6d0c6ddc"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("2973c7e0-b4c0-5afd-bd43-03b557731fd1"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("2fbabf3d-f712-539d-85cd-ffdc1d48ee35"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("33902141-f3f8-5eb8-9b97-81cdf2e0e34e"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("4375e917-21b4-5094-9c40-19f41989572a"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("5b003e53-609b-5391-85ea-09e5c1357893"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("6e11295d-94e7-516a-a5c2-d446bfb4937b"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("83db5f26-e51a-5dc7-b289-e177badb9785"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("8a88b73b-908f-516b-ab60-fe80223f1e15"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("9173b7b9-9537-536f-bb4d-8dcc0866e0d0"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("9934b416-bd00-5240-91c7-a81ec925462c"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("9afaf766-4152-552c-86cc-1abb6ed67bd3"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("a2bf9d8c-75cb-54a6-a951-5dba67aaaea1"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("b5c13228-5b1b-5ae6-a6cf-5a4210c0c305"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("c19048a2-9e51-528f-8521-e270d891cda1"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("c9d395df-f76d-59ef-b2a8-1d5faebc6cd8"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("cbb640de-0ae4-5a30-8484-6cc0f6ca320d"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("d645a2ca-cb62-5c9c-b4c1-af250b6b1586"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("d88b8c85-0005-5a80-8578-c39efe5e06fd"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("dba2860f-bfcb-50be-9426-eef33891136a"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("dbdb5535-cb17-537d-9d03-defd02768310"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("eecec807-e0bd-55bc-8dde-30420cba6080"));

            migrationBuilder.AlterColumn<string>(
                name: "map_url",
                table: "pois",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "pois",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("04fb45c2-dc26-476c-bcb9-b9695f0271da"),
                columns: new[] { "created_at", "tts_content", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 16, 3, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Diem dung chan dau tien cua tuyen am thuc, noi bat voi hai san binh dan va khong khi nhon nhip ve dem.", new DateTimeOffset(new DateTime(2026, 4, 16, 3, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0f7fb649-d0ba-4bb7-9c05-d5db40cbdf01"),
                columns: new[] { "audio_url", "content_type", "created_at", "tts_content", "updated_at" },
                values: new object[] { "https://example.com/audio/ben-thanh-market.mp3", 1, new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("4ebc7203-0ca9-4312-b8f8-6f49169417e1"),
                columns: new[] { "created_at", "tts_content", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ben Thanh Market is one of the city's most recognizable cultural and commercial landmarks.", new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("5b5b6512-88af-4d0b-9f7b-85f3587b3d9e"),
                columns: new[] { "audio_url", "content_type", "created_at", "tts_content", "updated_at" },
                values: new object[] { "https://example.com/audio/notre-dame-cathedral.mp3", 1, new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("15fc7351-ee99-461d-8c56-8f7e181b5ee1"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Am thuc", "Gian hang bo la lot va nuong vi than, thich hop cho nhom sinh vien di an toi.", "https://example.com/images/bo-la-lot-co-lan.jpg", "https://maps.google.com/?q=10.7604,106.6818", "Bo La Lot Co Lan" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("31ab5dfa-4db0-4f37-b280-d82d01f5c34c"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Trang mieng", "Gian kem cuon va mon trang mieng phuc vu du khach sau khi tham quan loat diem am thuc.", "https://example.com/images/kem-cuon-dem-sai-gon.jpg", "https://maps.google.com/?q=10.7592,106.6819", "Kem Cuon Dem Sai Gon" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("347dca58-717a-44cc-a470-0d12d2f039d1"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Am thuc", "Quan oc mo cua toi, phuc vu cac mon oc nuong, hap va xao ngay gan khu ky tuc xa.", "https://example.com/images/oc-vinh-khanh-198.jpg", "https://maps.google.com/?q=10.7599,106.6813", "Oc Vinh Khanh 198" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
                columns: new[] { "description", "map_url", "name" },
                values: new object[] { "Nha tho Duc Ba Sai Gon voi kien truc Phap tieu bieu.", "https://maps.google.com/?q=10.7798,106.6990", "Notre-Dame Cathedral" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"),
                columns: new[] { "category_label", "description", "map_url", "name" },
                values: new object[] { "Cong vien", "Cong vien xanh phu hop cho di bo va thu gian.", "https://maps.google.com/?q=10.7778,106.6927", "Tao Dan Park" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Mon an dac san", "Quan mi tron va hoanh thanh la diem ket noi giua khach du lich va sinh vien khu vuc.", "https://example.com/images/mi-tron-pho-dem.jpg", "https://maps.google.com/?q=10.7606,106.6828", "Mi Tron Pho Dem" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("99d5b24a-8ef9-48cf-ad63-c4b5107f8b25"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Mon an dac san", "Hang pha lau mang phong vi duong pho, phu hop de mo phong noi dung am thuc dac trung.", "https://example.com/images/pha-lau-hem-99.jpg", "https://maps.google.com/?q=10.7615,106.6803", "Pha Lau Hem 99" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
                columns: new[] { "description", "map_url", "name" },
                values: new object[] { "Khu cho noi tieng o trung tam TP.HCM.", "https://maps.google.com/?q=10.7720,106.6983", "Ben Thanh Market" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a4134f4e-0e41-447d-b791-403743213e0d"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Mon nuoc", "Quan chao suon mo som va ban muon, huong toi khach dia phuong va sinh vien o tro.", "https://example.com/images/chao-suon-dem-phu-dinh.jpg", "https://maps.google.com/?q=10.7613,106.6812", "Chao Suon Dem Phu Dinh" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
                columns: new[] { "category_label", "description", "map_url", "name" },
                values: new object[] { "Bao tang", "Bao tang gioi thieu lich su va van hoa thanh pho.", "https://maps.google.com/?q=10.7765,106.7010", "Ho Chi Minh City Museum" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("ba80c3f5-fbbf-4586-b70c-55f70b2787de"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Do nuong", "Xe nuong dem voi cac mon thit xien, bach tuoc va rau cu nuong da toi.", "https://example.com/images/nuong-da-toi-24h.jpg", "https://maps.google.com/?q=10.7595,106.6804", "Nuong Da Toi 24h" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c2bfa8d1-331d-4a6d-809f-01c1b248699c"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "Mon nuoc", "To bun thai vi chua cay la diem dung pho bien cua tuyen tham quan am thuc.", "https://example.com/images/bun-thai-hai-san-co-may.jpg", "https://maps.google.com/?q=10.7610,106.6822", "Bun Thai Hai San Co May" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("daeb6942-24d9-4d7e-89ec-b4836afefdae"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "An vat", "Xe banh trang nuong phong cach Da Lat dat ngay lo vao khu tro sinh vien.", "https://example.com/images/banh-trang-nuong-ktx.jpg", "https://maps.google.com/?q=10.7601,106.6799", "Banh Trang Nuong KTX" });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13"),
                columns: new[] { "category_label", "description", "image_url", "map_url", "name" },
                values: new object[] { "An vat", "Quan nuoc va an vat nham toi uu cho luong khach tre quanh ky tuc xa.", "https://example.com/images/tra-chanh-sinh-vien-99.jpg", "https://maps.google.com/?q=10.7608,106.6808", "Tra Chanh Sinh Vien 99" });

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
                columns: new[] { "description", "name" },
                values: new object[] { "Tuyen tham quan nhanh gom cho, nha tho va bao tang trung tam thanh pho.", "Sai Gon Diem Den Trung Tam" });

            migrationBuilder.UpdateData(
                table: "tours",
                keyColumn: "id",
                keyValue: new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
                columns: new[] { "description", "name" },
                values: new object[] { "Tuyen am thuc dem cho khu Vinh Khanh va cac diem an uong gan ky tuc xa.", "Vinh Khanh Food Walk" });
        }
    }
}
