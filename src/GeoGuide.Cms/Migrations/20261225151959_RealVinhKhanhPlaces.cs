using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <summary>
    /// Replaces the made-up Vĩnh Khánh shops with real ones and corrects two places in the centre.
    /// Written by hand instead of the generated deletes: the samples are only hidden, so their listening history stays,
    /// and a place that an admin has already renamed or moved is left alone.
    /// </summary>
    public partial class RealVinhKhanhPlaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE pois SET is_deleted = true, is_active = false, updated_at = now()
                FROM (VALUES
                    ('347dca58-717a-44cc-a470-0d12d2f039d1'::uuid, 'Ốc Vĩnh Khánh 198', 10.7599, 106.6813),
                    ('15fc7351-ee99-461d-8c56-8f7e181b5ee1'::uuid, 'Bò Lá Lốt Cô Lan', 10.7604, 106.6818),
                    ('f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13'::uuid, 'Trà Chanh Sinh Viên 99', 10.7608, 106.6808),
                    ('ba80c3f5-fbbf-4586-b70c-55f70b2787de'::uuid, 'Nướng Dạ Tối 24h', 10.7595, 106.6804),
                    ('a4134f4e-0e41-447d-b791-403743213e0d'::uuid, 'Cháo Sườn Đêm Phú Định', 10.7613, 106.6812),
                    ('daeb6942-24d9-4d7e-89ec-b4836afefdae'::uuid, 'Bánh Tráng Nướng KTX', 10.7601, 106.6799),
                    ('c2bfa8d1-331d-4a6d-809f-01c1b248699c'::uuid, 'Bún Thái Hải Sản Cô Mây', 10.7610, 106.6822),
                    ('31ab5dfa-4db0-4f37-b280-d82d01f5c34c'::uuid, 'Kem Cuộn Đêm Sài Gòn', 10.7592, 106.6819),
                    ('99d5b24a-8ef9-48cf-ad63-c4b5107f8b25'::uuid, 'Phá Lấu Hẻm 99', 10.7615, 106.6803),
                    ('6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8'::uuid, 'Mì Trộn Phố Đêm', 10.7606, 106.6828)
                ) AS sample (id, name, latitude, longitude)
                WHERE pois.id = sample.id AND pois.name = sample.name
                    AND pois.latitude = sample.latitude AND pois.longitude = sample.longitude;

                UPDATE pois SET latitude = 10.774522, longitude = 106.692805, trigger_radius_meters = 150, updated_at = now()
                WHERE id = '5807657e-240d-42cb-b6e8-b46fd35652ce' AND latitude = 10.7778 AND longitude = 106.6927 AND trigger_radius_meters = 100;
                UPDATE pois SET latitude = 10.775911, longitude = 106.699621, trigger_radius_meters = 75, updated_at = now()
                WHERE id = 'a76542f8-e34f-45ee-96c9-0e3961c4ca30' AND latitude = 10.7765 AND longitude = 106.7010 AND trigger_radius_meters = 75;
                """);

            migrationBuilder.InsertData(
                table: "pois",
                columns: new[] { "id", "approval_status", "category_key", "category_label", "cooldown_minutes", "created_at", "description", "image_url", "is_active", "is_deleted", "latitude", "longitude", "map_url", "name", "priority", "tenant_id", "trigger_radius_meters", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"), 1, "food-street", "Ốc và hải sản", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc ở số 383 Vĩnh Khánh, khởi đầu từ một xe ốc nhỏ.", null, true, false, 10.761685, 106.702364, null, "Ốc Thảo", 3, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 25, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"), 1, "food-street", "Ốc và hải sản", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc và hải sản ở số 37 Vĩnh Khánh.", null, true, false, 10.761393, 106.70269500000001, null, "Ốc Vũ", 4, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 30, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"), 1, "food-street", "Ốc và hải sản", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc hơn hai mươi năm tuổi ở số 534 Vĩnh Khánh, có tên trong cẩm nang Michelin.", null, true, false, 10.760994, 106.703174, null, "Ốc Oanh", 5, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 35, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"), 1, "food-street", "Quán nhậu", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán nhậu và lẩu nướng mở khuya ở số 531 Vĩnh Khánh.", null, true, false, 10.761118, 106.705416, null, "Lãng Quán", 6, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 30, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"), 1, "food-street", "Ẩm thực", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Con phố dài khoảng một cây số với nhiều quán ốc và hải sản, đông nhất vào buổi tối.", null, true, false, 10.764192, 106.701314, null, "Phố ẩm thực Vĩnh Khánh", 1, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 40, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"), 1, "food-street", "Món bún", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán bún thịt nướng ở số 14 Vĩnh Khánh.", null, true, false, 10.760789000000001, 106.706806, null, "Bún thịt nướng Cô Nga", 7, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 30, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"), 1, "food-street", "Ốc và hải sản", 15, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc và hải sản bình dân ở số 361 Vĩnh Khánh.", null, true, false, 10.761912000000001, 106.702156, null, "Ốc Phát", 2, new Guid("f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0"), 25, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "poi_audios",
                columns: new[] { "id", "audio_url", "content_type", "created_at", "is_deleted", "language_code", "poi_id", "tts_content", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0516cb1c-dceb-5559-8a0c-41ca31bf858a"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"), "Bạn đang ở đầu phố ẩm thực Vĩnh Khánh, phía đường Bến Vân Đồn. Con phố dài khoảng một cây số, chạy đến đường Tôn Đản, và được thành phố quy hoạch thành phố ẩm thực vào năm 2018. Nơi đây nổi tiếng nhất với ốc và hải sản. Năm 2025, tạp chí Time Out xếp Vĩnh Khánh thứ mười trong danh sách những con đường thú vị nhất thế giới. Phố đông nhất vào buổi tối.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("23fc3a3b-8670-5405-b913-dd0bbee54a30"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"), "Bạn đang ở gần Ốc Oanh, số 534 Vĩnh Khánh. Quán đã mở hơn hai mươi năm và có tên trong cẩm nang Michelin. Món được nhiều khách gọi là càng ghẹ rang muối ớt, sò điệp nướng mỡ hành và ốc hương. Quán mở từ đầu giờ chiều đến khuya và thường đông nhất sau bảy giờ tối.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("29809e23-b23e-5f8a-96eb-d5c22d7a0535"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"), "You are near Bun Thit Nuong Co Nga, at 14 Vinh Khanh Street. A bowl of rice noodles comes with grilled pork, fried spring rolls, fresh herbs and pickles. To try a bit of everything, ask for the special bowl.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("2c2d6b0e-23cb-53c0-bfcf-7e13aa9b38ee"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"), "Close to you is Oc Thao, at 383 Vinh Khanh Street. It began as a small snail cart and is now one of the familiar snail restaurants on the street. Try the oysters fried with garlic butter, or the snails grilled with chilli salt or spring onion oil.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("500ae527-0a19-5772-8602-43da9696135c"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"), "Close to you is Lang Quan, at 531 Vinh Khanh Street. It is a casual late-night restaurant with grilled dishes, hot pots, beef, pork and seafood. It is a good place to sit for a while with friends.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("606e6b10-ea57-5f32-920c-308cafe29bef"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"), "You are near Oc Oanh, at 534 Vinh Khanh Street. It has been open for more than twenty years and is listed in the Michelin Guide. Many guests order crab claws with chilli salt, scallops grilled with spring onion oil, and sweet snails. It opens from early afternoon until late, and is usually busiest after seven in the evening.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("6c9bfd83-c01e-5181-8b6d-f5555073f758"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"), "Gần bạn là quán Ốc Thảo, ở số 383 Vĩnh Khánh. Quán khởi đầu từ một xe ốc nhỏ, nay là một trong những quán ốc quen thuộc của phố. Bạn có thể thử hàu xào bơ tỏi, ốc gai nướng muối ớt hoặc ốc tỏi nướng mỡ hành.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("70252850-740d-5b59-9dc4-f8af43fc1fc0"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"), "Bạn đang ở gần quán Bún thịt nướng Cô Nga, số 14 Vĩnh Khánh. Tô bún có thịt nướng, chả giò, rau thơm và đồ chua. Nếu muốn ăn mỗi thứ một ít, bạn hãy gọi tô đặc biệt.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("73bee01c-ea97-5b88-b4d8-678e95a8e48f"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"), "You are near Oc Vu, at 37 Vinh Khanh Street. It serves many dishes of snails, clams, scallops and crab. Popular choices are mud creeper snails in coconut milk, scallops grilled with spring onion oil, and salt-roasted crab claws.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("826e21d1-7812-54d1-a5c0-dd33d1bb41a5"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"), "Bạn đang ở gần quán Ốc Vũ, số 37 Vĩnh Khánh. Quán có nhiều món ốc, nghêu, sò và cua. Những món hay được nhắc đến là ốc len xào dừa, sò điệp nướng mỡ hành và càng ghẹ rang muối.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("89e2df85-41df-549b-8b9f-c97a8f3d9d12"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"), "You are at the start of Vinh Khanh Food Street, on the Ben Van Don side. The street runs for about one kilometre to Ton Dan Street, and the city made it a food street in 2018. It is best known for snails and seafood. In 2025, Time Out magazine ranked it tenth among the coolest streets in the world. It is busiest in the evening.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("928eddcb-97d7-5188-9fb4-99e2f6a72c50"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"), "Gần bạn là Lãng Quán, ở số 531 Vĩnh Khánh. Đây là quán nhậu bình dân mở đến khuya, bán các món nướng, lẩu, bò, heo và hải sản. Quán hợp để ngồi lâu cùng nhóm bạn.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("e2e0d4be-991d-54f9-8964-239dc3c18408"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "vi", new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"), "Gần bạn là quán Ốc Phát, ở số 361 Vĩnh Khánh. Quán bán nhiều loại ốc như ốc móng tay, ốc hương và ốc mỡ. Ngoài hải sản, bạn có thể gọi cơm chiên cá mặn, chân gà hoặc lẩu Thái để ăn cùng nhóm bạn.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("f4a952f7-42d4-5e71-ad88-1e1794311eca"), null, 2, new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en", new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"), "Close to you is Oc Phat, at 361 Vinh Khanh Street. It serves many kinds of snails and shellfish, such as razor clams and sweet snails. Besides seafood, you can order salted fish fried rice, chicken feet or a Thai hot pot to share.", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "tour_poi_mappings",
                columns: new[] { "poi_id", "tour_id", "order_index" },
                values: new object[,]
                {
                    { new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 3 },
                    { new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 4 },
                    { new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 5 },
                    { new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 6 },
                    { new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 1 },
                    { new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 7 },
                    { new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"), 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0516cb1c-dceb-5559-8a0c-41ca31bf858a"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("23fc3a3b-8670-5405-b913-dd0bbee54a30"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("29809e23-b23e-5f8a-96eb-d5c22d7a0535"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("2c2d6b0e-23cb-53c0-bfcf-7e13aa9b38ee"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("500ae527-0a19-5772-8602-43da9696135c"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("606e6b10-ea57-5f32-920c-308cafe29bef"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("6c9bfd83-c01e-5181-8b6d-f5555073f758"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("70252850-740d-5b59-9dc4-f8af43fc1fc0"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("73bee01c-ea97-5b88-b4d8-678e95a8e48f"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("826e21d1-7812-54d1-a5c0-dd33d1bb41a5"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("89e2df85-41df-549b-8b9f-c97a8f3d9d12"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("928eddcb-97d7-5188-9fb4-99e2f6a72c50"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("e2e0d4be-991d-54f9-8964-239dc3c18408"));

            migrationBuilder.DeleteData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("f4a952f7-42d4-5e71-ad88-1e1794311eca"));

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "tour_poi_mappings",
                keyColumns: new[] { "poi_id", "tour_id" },
                keyValues: new object[] { new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"), new Guid("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2") });

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"));

            migrationBuilder.DeleteData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"));

            migrationBuilder.Sql("""
                UPDATE pois SET is_deleted = false, is_active = true, updated_at = now()
                FROM (VALUES
                    ('347dca58-717a-44cc-a470-0d12d2f039d1'::uuid, 'Ốc Vĩnh Khánh 198', 10.7599, 106.6813),
                    ('15fc7351-ee99-461d-8c56-8f7e181b5ee1'::uuid, 'Bò Lá Lốt Cô Lan', 10.7604, 106.6818),
                    ('f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13'::uuid, 'Trà Chanh Sinh Viên 99', 10.7608, 106.6808),
                    ('ba80c3f5-fbbf-4586-b70c-55f70b2787de'::uuid, 'Nướng Dạ Tối 24h', 10.7595, 106.6804),
                    ('a4134f4e-0e41-447d-b791-403743213e0d'::uuid, 'Cháo Sườn Đêm Phú Định', 10.7613, 106.6812),
                    ('daeb6942-24d9-4d7e-89ec-b4836afefdae'::uuid, 'Bánh Tráng Nướng KTX', 10.7601, 106.6799),
                    ('c2bfa8d1-331d-4a6d-809f-01c1b248699c'::uuid, 'Bún Thái Hải Sản Cô Mây', 10.7610, 106.6822),
                    ('31ab5dfa-4db0-4f37-b280-d82d01f5c34c'::uuid, 'Kem Cuộn Đêm Sài Gòn', 10.7592, 106.6819),
                    ('99d5b24a-8ef9-48cf-ad63-c4b5107f8b25'::uuid, 'Phá Lấu Hẻm 99', 10.7615, 106.6803),
                    ('6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8'::uuid, 'Mì Trộn Phố Đêm', 10.7606, 106.6828)
                ) AS sample (id, name, latitude, longitude)
                WHERE pois.id = sample.id AND pois.name = sample.name
                    AND pois.latitude = sample.latitude AND pois.longitude = sample.longitude;

                UPDATE pois SET latitude = 10.7778, longitude = 106.6927, trigger_radius_meters = 100, updated_at = now()
                WHERE id = '5807657e-240d-42cb-b6e8-b46fd35652ce' AND latitude = 10.774522 AND longitude = 106.692805 AND trigger_radius_meters = 150;
                UPDATE pois SET latitude = 10.7765, longitude = 106.7010, trigger_radius_meters = 75, updated_at = now()
                WHERE id = 'a76542f8-e34f-45ee-96c9-0e3961c4ca30' AND latitude = 10.775911 AND longitude = 106.699621 AND trigger_radius_meters = 75;
                """);
        }
    }
}
