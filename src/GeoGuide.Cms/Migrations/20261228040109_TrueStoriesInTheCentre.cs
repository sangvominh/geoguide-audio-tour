using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class TrueStoriesInTheCentre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0516cb1c-dceb-5559-8a0c-41ca31bf858a"),
                column: "tts_content",
                value: "Bạn đang ở đầu phố ẩm thực Vĩnh Khánh, phía đường Bến Vân Đồn. Con phố chạy đến đường Tôn Đản và trở thành phố ẩm thực từ tối 30 tháng 3 năm 2018. Nơi đây nổi tiếng nhất với các quán ốc. Năm 2025, tạp chí Time Out xếp Vĩnh Khánh thứ mười trong danh sách những con đường hấp dẫn nhất thế giới. Phố sôi động từ chiều đến khuya.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("23fc3a3b-8670-5405-b913-dd0bbee54a30"),
                column: "tts_content",
                value: "Bạn đang ở gần Ốc Oanh, số 534 Vĩnh Khánh. Quán có tên trong cẩm nang Michelin 2026 với các món hải sản nấu theo rất nhiều cách. Bàn đặt ngoài trời, không có máy lạnh. Món được giới thiệu là càng ghẹ rang muối ớt, bạch tuộc nướng và chân gà nướng. Theo cẩm nang Michelin, quán mở từ một giờ chiều đến ba giờ sáng.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("29809e23-b23e-5f8a-96eb-d5c22d7a0535"),
                column: "tts_content",
                value: "You are near Bun Thit Nuong Co Nga, at 14 Vinh Khanh Street. It serves rice noodles with grilled pork, fried spring rolls and pickles until late at night. To try a bit of everything, many guests order the special bowl.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7"),
                column: "tts_content",
                value: "You are at Tao Dan Park, one of the largest parks in the city, covering about ten hectares. It used to be the garden of the French Governor's palace, and later became a park of its own. People in old Saigon called it Ong Thuong Garden. A spring flower festival is held here every year before Tet.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("606e6b10-ea57-5f32-920c-308cafe29bef"),
                column: "tts_content",
                value: "You are near Oc Oanh, at 534 Vinh Khanh Street. It is listed in the 2026 Michelin Guide for seafood cooked in countless ways. The tables are in the open air, without air conditioning. Recommended dishes are crab claws with chilli salt, grilled octopus and grilled chicken feet. According to the Michelin Guide, it is open from one in the afternoon until three in the morning.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("70252850-740d-5b59-9dc4-f8af43fc1fc0"),
                column: "tts_content",
                value: "Bạn đang ở gần quán Bún thịt nướng Cô Nga, số 14 Vĩnh Khánh. Quán bán bún với thịt nướng, chả giò và đồ chua, mở đến khuya. Nếu muốn ăn mỗi thứ một ít, nhiều khách gọi tô đặc biệt.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("73bee01c-ea97-5b88-b4d8-678e95a8e48f"),
                column: "tts_content",
                value: "You are near Oc Vu, at 37 Vinh Khanh Street. It serves snails and seafood. Recommended dishes are scallops grilled with egg, jumping snails steamed with lemongrass, and snails grilled with chilli salt.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("826e21d1-7812-54d1-a5c0-dd33d1bb41a5"),
                column: "tts_content",
                value: "Bạn đang ở gần quán Ốc Vũ, số 37 Vĩnh Khánh. Quán bán ốc và hải sản. Những món được giới thiệu là sò điệp nướng trứng, ốc nhảy hấp sả và ốc tỏi nướng muối ớt.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("89e2df85-41df-549b-8b9f-c97a8f3d9d12"),
                column: "tts_content",
                value: "You are at the start of Vinh Khanh Food Street, on the Ben Van Don side. The street runs to Ton Dan Street and became a food street on the evening of the thirtieth of March 2018. It is best known for its snail restaurants. In 2025, Time Out magazine ranked it tenth among the coolest streets in the world. It is lively from the afternoon until late at night.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("9173b7b9-9537-536f-bb4d-8dcc0866e0d0"),
                column: "tts_content",
                value: "Bạn đang ở Công viên Tao Đàn, một trong những công viên lớn nhất thành phố, rộng khoảng mười héc ta. Khu này vốn là vườn của dinh Toàn quyền Pháp, sau được tách ra thành công viên. Người Sài Gòn xưa gọi đây là vườn Ông Thượng. Mỗi năm, trước Tết, hội hoa xuân được tổ chức tại đây.");

            migrationBuilder.InsertData(
                table: "poi_stories",
                columns: new[] { "id", "order_index", "poi_id", "sources", "texts" },
                values: new object[,]
                {
                    { new Guid("02d083fe-d02b-52e2-a8b3-716633126004"), 1, new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), "[{\"name\":\"hddmvn.net\",\"title\":\"Lịch sử Nhà thờ Đức Bà Sài Gòn\",\"url\":\"https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Notre-Dame Cathedral Basilica of Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Notre-Dame_Cathedral_Basilica_of_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Lớp gạch không cần áo\",\"script\":\"Bạn đang ở Nhà thờ Đức Bà Sài Gòn. Hãy nhìn những bức tường đỏ: người ta xây xong rồi để trần, không tô trát gì cả. Gạch được đưa từ Pháp sang, và gần một thế kỷ rưỡi sau vẫn giữ màu hồng tươi. Gạch từ thành phố nào thì mỗi nơi ghi một khác: có tài liệu viết Marseille, có tài liệu viết Toulouse. Bản thiết kế của ông Bourard được chọn từ mười tám đồ án. Viên đá đầu tiên đặt ngày 7 tháng 10 năm 1877, và nhà thờ khánh thành đúng lễ Phục sinh năm 1880.\"},{\"languageCode\":\"en\",\"title\":\"Bricks that need no coat\",\"script\":\"You are at the Notre-Dame Cathedral of Saigon. Look at the red walls: they were built and then left bare, with no plaster at all. The bricks came from France, and almost a century and a half later they still keep their bright colour. Which French city they came from depends on whom you ask: one history says Marseille, another says Toulouse. The design, by a man named Bourard, was chosen from eighteen entries. The first stone was laid on the seventh of October 1877, and the church opened on Easter Day 1880.\"}]" },
                    { new Guid("2cf502a5-e369-51d5-9ab4-dedbc8242cb4"), 1, new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"The Municipal Theatre\",\"url\":\"https://historicvietnam.com/the-municipal-theatre\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Saigoneer\",\"title\":\"From Swampland to Heartland: The History of Bến Thành Market\",\"url\":\"https://saigoneer.com/saigon-heritage/26144-from-swampland-to-heartland-the-history-of-b%E1%BA%BFn-th%C3%A0nh-market\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Nhà hát bị chê là phung phí\",\"script\":\"Bạn đang ở trước Nhà hát Thành phố. Đêm khai mạc, tháng 1 năm 1900, khách mời có cả hoàng tử Waldemar của Đan Mạch, và trên sân khấu là vở opera La Navarraise của Massenet, lần đầu được diễn ở châu Á. Nhưng không phải ai cũng vỗ tay. Công trình tốn hơn hai triệu rưỡi franc, và nhiều người ở cả Sài Gòn lẫn Pháp cho rằng số tiền ấy nên dùng để xây chợ mới hoặc điện nước. Mười bốn năm sau, thành phố mới có ngôi chợ đó: chợ Bến Thành.\"},{\"languageCode\":\"en\",\"title\":\"The theatre called a waste of money\",\"script\":\"You are in front of the Municipal Theatre, also called the Saigon Opera House. Prince Waldemar of Denmark was among the guests at the opening in January 1900, and the opera was Massenet's La Navarraise, performed for the first time in Asia. But not everyone applauded. The building cost more than two and a half million francs, and many people in Saigon and in France said the money should have gone to a new market or to public utilities. The city got that market fourteen years later: Ben Thanh.\"}]" },
                    { new Guid("32618119-1606-5971-838d-9597a5dc78d4"), 4, new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Notre-Dame Cathedral Basilica of Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Notre-Dame_Cathedral_Basilica_of_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Tin đồn về những giọt nước mắt\",\"script\":\"Tháng 10 năm 2005, có tin đồn rằng tượng Đức Mẹ trước nhà thờ đang khóc. Người ta nói thấy một vệt nước chảy dọc má phải của tượng. Hàng nghìn người đổ về, đông đến mức chính quyền phải chặn xe quanh nhà thờ. Các vị lãnh đạo Công giáo ở Việt Nam khi đó cho biết họ không xác nhận được chuyện tượng khóc. Đến nay, câu chuyện vẫn dừng ở đó: một tin đồn, và một đám đông có thật.\"},{\"languageCode\":\"en\",\"title\":\"A rumour of tears\",\"script\":\"In October 2005 word spread that the statue of Our Lady in front of the church was crying. People said they saw a trace of water running down her right cheek. Thousands came, so many that the authorities stopped the traffic around the church. The leaders of the Catholic Church in Vietnam said they could not confirm the tears. That is where the story still stands: a rumour, and a crowd that was very real.\"}]" },
                    { new Guid("6b40ba30-b364-53ad-8a34-41f356cb6ea6"), 1, new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "[{\"name\":\"VnExpress\",\"title\":\"Bốn năm xây dựng Dinh Độc Lập\",\"url\":\"https://vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Người ra lệnh xây không kịp ở\",\"script\":\"Bạn đang ở Dinh Độc Lập. Tòa nhà này ra đời vì một vụ ném bom. Trước đây, ở chỗ này là dinh Norodom, người Pháp hoàn thành năm 1871. Ngày 27 tháng 2 năm 1962, hai phi công của chính quân đội Việt Nam Cộng hòa, Phạm Phú Quốc và Nguyễn Văn Cử, ném bom nơi ở của Tổng thống Ngô Đình Diệm. Cánh trái hư hại nặng đến mức không sửa được, nên ông Diệm cho san bằng và xây dinh mới từ tháng 7 năm đó. Nhưng ông bị giết ngày 2 tháng 11 năm 1963, khi công trình còn dang dở. Dinh khánh thành ngày 31 tháng 10 năm 1966, và người bước vào là Nguyễn Văn Thiệu.\"},{\"languageCode\":\"en\",\"title\":\"Built by a man who never lived in it\",\"script\":\"You are at the Independence Palace. This building exists because of a bombing. An older palace, Norodom, finished by the French in 1871, used to stand here. On the twenty-seventh of February 1962, two pilots of South Vietnam's own air force, Pham Phu Quoc and Nguyen Van Cu, bombed the home of President Ngo Dinh Diem. The left wing was damaged beyond repair, so Diem had the palace levelled, and work on a new one began that July. But he was killed on the second of November 1963, with the work unfinished. The palace opened on the thirty-first of October 1966, and the man who moved in was Nguyen Van Thieu.\"}]" },
                    { new Guid("6d5d171d-b4a3-55a2-a7b5-925fc3b5fee2"), 1, new Guid("97076944-e23c-593b-9465-879238695de6"), "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"Debunking the Eiffel myth\",\"url\":\"https://www.historicvietnam.com/debunking-the-eiffel-myth/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Saigon Central Post Office\",\"url\":\"https://en.wikipedia.org/wiki/Saigon_Central_Post_Office\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Không phải của ông Eiffel\",\"script\":\"Bạn đang ở Bưu điện Trung tâm Sài Gòn. Nếu có ai nói tòa nhà này do Gustave Eiffel thiết kế, đừng vội tin. Nhà nghiên cứu Tim Doling đã đi tìm gốc của câu chuyện đó, và lần ra một tập tài liệu hướng dẫn thuyết minh in năm 1990. Còn báo chí thời xây dựng thì ghi một cái tên khác: Alfred Foulhoux, kiến trúc sư trưởng của Nam Kỳ. Báo Le Temps viết như vậy năm 1888, và một tạp chí kiến trúc nhắc lại năm 1891, khi tòa nhà hoàn thành. Vài tháng sau, tháng 1 năm 1892, Foulhoux đột ngột qua đời. Đây là công trình lớn cuối cùng của ông.\"},{\"languageCode\":\"en\",\"title\":\"Not by Mr Eiffel\",\"script\":\"You are at the Saigon Central Post Office. If someone tells you that Gustave Eiffel designed it, do not believe it too quickly. The historian Tim Doling went looking for the origin of that story and traced it to a guide's handbook from 1990. Newspapers from the time of construction give another name: Alfred Foulhoux, chief architect of Cochinchina. The Paris paper Le Temps said so in 1888, and an architecture journal repeated it in 1891, when the building was finished. A few months later, in January 1892, Foulhoux died suddenly. This was his last major work.\"}]" },
                    { new Guid("6dd8ed55-f813-5374-b635-77859caeeb19"), 4, new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "[{\"name\":\"VnExpress\",\"title\":\"Cẩm nang du lịch Dinh Độc Lập\",\"url\":\"https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Hai lần trong tháng Tư\",\"script\":\"Tháng 4 năm 1975, chiến tranh chạm vào tòa nhà này hai lần. Ngày 8, phi công Nguyễn Thành Trung cất cánh từ Biên Hòa rồi ném bom xuống dinh. Một quả trúng mái, thiệt hại nhẹ, và dấu vết vẫn được đánh dấu trên sân thượng. Trưa ngày 30, xe tăng húc đổ cổng dinh. Tổng thống Dương Văn Minh được đưa bằng xe Jeep đến Đài phát thanh Sài Gòn để tuyên bố đầu hàng. Trong sân, bạn có thể tìm hai chiếc xe tăng mang số 843 và 390, cùng chiếc xe Jeep ấy.\"},{\"languageCode\":\"en\",\"title\":\"Twice in one April\",\"script\":\"In April 1975 the war touched this building twice. On the eighth, the pilot Nguyen Thanh Trung took off from Bien Hoa and bombed the palace. One bomb hit the roof and did little damage; the spot is still marked up there. At noon on the thirtieth, tanks broke through the gates. President Duong Van Minh was driven by jeep to the Saigon radio station to announce the surrender. In the grounds you can look for two tanks numbered 843 and 390, and for that jeep.\"}]" },
                    { new Guid("6e23ccd8-6d4c-51fa-a850-4beff20cf7ab"), 2, new Guid("97076944-e23c-593b-9465-879238695de6"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Saigon Central Post Office\",\"url\":\"https://en.wikipedia.org/wiki/Saigon_Central_Post_Office\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Hai tấm bản đồ và một bức tường nhà khoa học\",\"script\":\"Trước khi vào, hãy tìm những tấm biển trên tường ngoài: Morse, Ampère, Volta, Ohm, Faraday. Đó là tên những người đặt nền cho điện và điện báo, vì thời ấy bưu điện cũng là nơi đánh điện tín. Người Sài Gòn gọi nơi này là Sở Dây thép. Bước qua cửa, bạn sẽ thấy hai tấm bản đồ lớn vẽ năm 1892. Một tấm là các đường dây điện báo ở miền Nam Việt Nam và Campuchia. Tấm kia là Sài Gòn và vùng phụ cận hơn một thế kỷ trước. Thử tìm xem chỗ bạn đang đứng khi đó nằm ở đâu.\"},{\"languageCode\":\"en\",\"title\":\"Two maps and a wall of scientists\",\"script\":\"Before you go in, look for the plaques on the outside wall: Morse, Ampère, Volta, Ohm, Faraday. These people laid the groundwork for electricity and the telegraph, because in those days a post office also sent telegrams. People in Saigon called this place the Wire Office. Inside the door hang two large maps from 1892. One shows the telegraph lines of southern Vietnam and Cambodia. The other shows Saigon and its surroundings more than a century ago. Try to find the spot where you are standing.\"}]" },
                    { new Guid("a114820e-2765-5975-aa32-1b963985bdec"), 3, new Guid("97076944-e23c-593b-9465-879238695de6"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Dương Văn Ngộ\",\"url\":\"https://en.wikipedia.org/wiki/D%C6%B0%C6%A1ng_V%C4%83n_Ng%E1%BB%99\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Saigon Central Post Office\",\"url\":\"https://en.wikipedia.org/wiki/Saigon_Central_Post_Office\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Người viết thư thuê cuối cùng\",\"script\":\"Suốt ba thập niên, trong bưu điện này có một ông cụ ngồi viết thư giùm người khác. Ông tên Dương Văn Ngộ, sinh năm 1930 ở Sài Gòn. Ông vào làm chính thức tại đây năm 1948, bắt đầu bằng việc phân loại thư. Đến tuổi nghỉ hưu, năm 1990, ông xin ở lại bàn viết thư thuê. Ông đọc và viết được tiếng Việt, tiếng Pháp và tiếng Anh, nên đã viết hàng nghìn lá thư gửi đi khắp thế giới. Ông nghỉ hẳn năm 2021, khi đã ngoài chín mươi, và mất ngày 1 tháng 8 năm 2023. Người ta gọi ông là người viết thư thuê cuối cùng.\"},{\"languageCode\":\"en\",\"title\":\"The last public letter writer\",\"script\":\"For three decades an old man sat in this post office writing letters for other people. His name was Duong Van Ngo, born in Saigon in 1930. He became an official employee here in 1948, starting with sorting the mail. When he could have retired, in 1990, he asked to stay on at the letter-writing desk. He could read and write Vietnamese, French and English, and he wrote thousands of letters to people all over the world. He finally stopped in 2021, past the age of ninety, and died on the first of August 2023. People called him the last public letter writer.\"}]" },
                    { new Guid("a3c8c70b-ab2f-5647-bbfc-b2be096842ef"), 3, new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"The Municipal Theatre\",\"url\":\"https://historicvietnam.com/the-municipal-theatre\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Opera House\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Opera_House\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Khi sân khấu thành nghị trường\",\"script\":\"Có hơn hai mươi năm, trong nhà hát này gần như không ai hát. Sau Hiệp định Genève năm 1954, đây là chỗ ở tạm của những người di cư từ miền Bắc. Rồi tòa nhà được sửa thành nơi họp Quốc hội của Việt Nam Cộng hòa, và từ năm 1967 là Hạ nghị viện. Nơi từng đặt ghế cho khán giả trở thành chỗ ngồi của các dân biểu. Mãi đến cuối những năm 1970, tòa nhà mới trở lại làm nhà hát. Bây giờ, nếu bạn mua vé xem một buổi diễn, bạn đang ngồi trong một nghị trường cũ.\"},{\"languageCode\":\"en\",\"title\":\"When the stage became a parliament\",\"script\":\"For more than twenty years hardly anyone sang in this theatre. After the Geneva Agreement of 1954 it gave shelter to people who had moved from the north. Then it was turned into the National Assembly of the Republic of Vietnam, and from 1967 it was the Lower House. Where the audience used to sit, deputies took their places. Only in the late 1970s did the building become a theatre again. If you buy a ticket for a show today, you will be sitting in a former parliament.\"}]" },
                    { new Guid("a752d5e6-2f17-5e81-ab47-4b07ebf5db86"), 3, new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), "[{\"name\":\"hddmvn.net\",\"title\":\"Lịch sử Nhà thờ Đức Bà Sài Gòn\",\"url\":\"https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Notre-Dame Cathedral Basilica of Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Notre-Dame_Cathedral_Basilica_of_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Chiếc bệ đổi tượng\",\"script\":\"Hãy nhìn bức tượng trước nhà thờ. Chiếc bệ dưới chân tượng có tuổi đời lớn hơn tượng. Năm 1903, người Pháp dựng ở đây tượng đồng giám mục Bá Đa Lộc dắt tay hoàng tử Cảnh. Năm 1945, tượng bị phá, chỉ còn lại chiếc bệ đá trống. Mười bốn năm sau, một bức tượng mới từ Ý sang: Đức Mẹ Hòa Bình, tạc bằng đá cẩm thạch trắng, cao 4,6 mét, nặng 5,8 tấn. Tượng được đặt lên chiếc bệ cũ ngày 16 tháng 2 năm 1959. Cũng từ đó, mọi người quen gọi nơi này là Nhà thờ Đức Bà.\"},{\"languageCode\":\"en\",\"title\":\"The pedestal that changed statues\",\"script\":\"Look at the statue in front of the church. The pedestal is older than the statue on top of it. In 1903 the French put up a bronze of Bishop Pigneau de Béhaine here, leading young Prince Canh by the hand. In 1945 it was torn down, and only the empty stone base was left. Fourteen years later a new statue came from Italy: Our Lady of Peace, in white marble, 4.6 metres tall and weighing 5.8 tonnes. She was placed on the old base on the sixteenth of February 1959. Since then people have called this church Notre-Dame.\"}]" },
                    { new Guid("af680f55-49c1-5052-b72e-1a1f8fe67b34"), 2, new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"), "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"The Municipal Theatre\",\"url\":\"https://historicvietnam.com/the-municipal-theatre\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Opera House\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Opera_House\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Mặt tiền từng bị lột hoa văn\",\"script\":\"Những bức tượng và hoa văn trên mặt tiền đã có lúc biến mất. Trong những năm quân Nhật chiếm đóng, chúng bị gỡ bỏ. Vì sao thì tài liệu kể khác nhau. Có nơi viết là để nhà hát trông mới hơn, vì nhiều người chê nó rườm rà. Nhà nghiên cứu Tim Doling thì viết rằng chính quyền thân Vichy muốn xóa biểu tượng của nền Cộng hòa Pháp. Năm 1944, bom của quân Đồng minh lại làm nhà hát hư hại nặng. Phải đến dịp Sài Gòn tròn 300 năm, năm 1998, một phần mặt tiền mới được phục hồi như bạn đang thấy.\"},{\"languageCode\":\"en\",\"title\":\"The front that lost its decoration\",\"script\":\"The statues and ornaments on the front once disappeared. They were taken down during the years of the Japanese occupation, and the sources disagree about why. One says it was to make the theatre look newer, because people found it too ornate. The historian Tim Doling writes that the Vichy authorities wanted to remove symbols of the French Republic. In 1944 Allied bombs badly damaged the building as well. Only in 1998, when Saigon turned 300, was part of the front restored to what you see now.\"}]" },
                    { new Guid("cfceb8e9-169a-5382-a45c-c143662ee4f5"), 2, new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "[{\"name\":\"VnExpress\",\"title\":\"Bốn năm xây dựng Dinh Độc Lập\",\"url\":\"https://vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress\",\"title\":\"Cẩm nang du lịch Dinh Độc Lập\",\"url\":\"https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Tòa nhà viết bằng chữ\",\"script\":\"Hãy nhìn mặt trước của dinh như nhìn một trang giấy. Kiến trúc sư Ngô Viết Thụ, người Việt đầu tiên đoạt giải Khôi nguyên La Mã, thiết kế mặt bằng giống chữ Cát, nghĩa là tốt lành. Những đường nét khác trên tòa nhà cũng được đọc thành chữ Hán: chữ Khẩu, chữ Tam, chữ Vương, chữ Chủ, chữ Hưng, gửi vào đó mong ước về tự do ngôn luận, độc lập và hưng thịnh. Còn bức rèm đá che tầng hai mô phỏng những đốt trúc. Một tòa nhà bê tông rất hiện đại, nhưng nói bằng những ký hiệu rất xưa.\"},{\"languageCode\":\"en\",\"title\":\"A building written in characters\",\"script\":\"Look at the front of the palace as if it were a page. The architect, Ngo Viet Thu, was the first Vietnamese to win the Rome Prize. He gave the building a ground plan like the Chinese character for good fortune. Other lines of the building are read as characters too: mouth, three, king, master and rise, carrying wishes for free speech, independence and prosperity. The stone screen across the second floor imitates joints of bamboo. It is a very modern concrete building that speaks in very old signs.\"}]" },
                    { new Guid("ebc22099-cd8a-5e83-a5be-92b40bdac78a"), 3, new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"), "[{\"name\":\"VnExpress\",\"title\":\"Cẩm nang du lịch Dinh Độc Lập\",\"url\":\"https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Dưới chân bạn có một đường hầm\",\"script\":\"Bên dưới dinh là tầng hầm dài 72,5 mét, do kỹ sư Phan Văn Điền thiết kế. Tường được bọc thép dày năm ly và có hệ thống thông gió riêng. Ở đó có đài phát thanh, tổng đài và phòng giải mã, dùng máy móc do Mỹ viện trợ trong những năm 1960. Khu sâu nhất có tường bê tông dày 1,6 mét, được tính để chịu bom nặng hai tấn. Từ văn phòng ở tầng hai có cầu thang xuống thẳng khu này. Nếu vào tham quan, bạn đi được một phần tầng hầm; riêng khu sâu nhất, theo cẩm nang của VnExpress, chưa mở cho khách.\"},{\"languageCode\":\"en\",\"title\":\"A bunker beneath your feet\",\"script\":\"Under the palace lies a basement 72.5 metres long, designed by the engineer Phan Van Dien. Its walls are lined with steel five millimetres thick, and it has its own ventilation. It held a radio station, a telephone exchange and a decoding room, with equipment supplied by the United States in the 1960s. The deepest part has concrete walls 1.6 metres thick, designed to withstand a two-tonne bomb. A staircase leads straight down to it from the office on the second floor. Visitors can walk through part of the basement; the deepest part, according to VnExpress, is not open yet.\"}]" },
                    { new Guid("f11931f8-0d7e-5342-8bb8-8b83a267c2b4"), 2, new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"), "[{\"name\":\"VietNamNet\",\"title\":\"Nhà thờ Đức Bà Sài Gòn chuẩn bị hạ dàn chuông cổ 28,5 tấn\",\"url\":\"https://dantocphattrien.vietnamnet.vn/nha-tho-duc-ba-sai-gon-chuan-bi-ha-dan-chuong-co-28-5-tan-81150.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"hddmvn.net\",\"title\":\"Lịch sử Nhà thờ Đức Bà Sài Gòn\",\"url\":\"https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Quả chuông nặng gần chín tấn\",\"script\":\"Khi mới khánh thành, nhà thờ chưa có hai chóp nhọn mà bạn đang thấy. Chúng được xây thêm vào năm 1895. Bên trong tháp treo sáu quả chuông đúc ở Pháp, mỗi quả mang tên một nốt nhạc. Quả lớn nhất là chuông Sol, nặng 8.785 ký, miệng rộng hơn hai mét. Theo một tài liệu về nhà thờ, chuông Sol chỉ ngân mỗi năm một lần, vào đêm Giáng sinh. Từ năm 2017, nhà thờ được trùng tu. Cuối năm 2026, ban trùng tu cho biết dự kiến năm 2027 sẽ hạ cả dàn chuông xuống đất để làm lại giá treo đã hư hỏng nặng.\"},{\"languageCode\":\"en\",\"title\":\"The bell that weighs almost nine tonnes\",\"script\":\"When the church opened, it did not have the two pointed spires you see now. They were added in 1895. Inside the towers hang six bells cast in France, each named after a musical note. The largest, called Sol, weighs 8,785 kilograms and is more than two metres wide at the mouth. According to one history of the church, Sol rings only once a year, on Christmas Eve. The church has been under restoration since 2017. At the end of 2026 the restoration team said it plans to lower all the bells to the ground in 2027, to rebuild the badly damaged frame that holds them.\"}]" }
                });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
                columns: new[] { "created_at", "description", "is_active", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc ở số 383 Vĩnh Khánh.", false, 10.760856, 106.704643, "[{\"name\":\"MIA.vn\",\"title\":\"Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4\",\"url\":\"https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.761436, 106.70267200000001, "[{\"name\":\"Vinpearl\",\"title\":\"Ăn sạch 11+ quán ngon phố ẩm thực Vĩnh Khánh chỉ thổ địa mới biết\",\"url\":\"https://vinpearl.com/vi/an-sach-11-quan-ngon-pho-am-thuc-vinh-khanh-chi-tho-dia-moi-biet\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"MIA.vn\",\"title\":\"Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4\",\"url\":\"https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/node/9584833474\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.779733, 106.699039, "[{\"name\":\"hddmvn.net\",\"title\":\"Lịch sử Nhà thờ Đức Bà Sài Gòn\",\"url\":\"https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Notre-Dame Cathedral Basilica of Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Notre-Dame_Cathedral_Basilica_of_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/801950766\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"),
                columns: new[] { "created_at", "description", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Công viên rộng khoảng mười héc ta, vốn là khu vườn của dinh Toàn quyền.", "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Tao Đàn Park\",\"url\":\"https://en.wikipedia.org/wiki/Tao_%C4%90%C3%A0n_Park\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/500888743\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("68609aa7-15af-5aa8-9403-bb95b1778b4b"),
                column: "sources",
                value: "[{\"name\":\"VnExpress\",\"title\":\"Bốn năm xây dựng Dinh Độc Lập\",\"url\":\"https://vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress\",\"title\":\"Cẩm nang du lịch Dinh Độc Lập\",\"url\":\"https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/39598493\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("79a73bbb-3938-56cf-b796-d9be2a121cc4"),
                columns: new[] { "created_at", "description", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc ở số 534 Vĩnh Khánh, có tên trong cẩm nang Michelin 2026.", 10.760723, 106.703309, "[{\"name\":\"MICHELIN Guide\",\"title\":\"Ốc Oanh\",\"url\":\"https://guide.michelin.com/en/ho-chi-minh/ho-chi-minh_2978179/restaurant/oc-oanh\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Vinpearl\",\"title\":\"Ăn sạch 11+ quán ngon phố ẩm thực Vĩnh Khánh chỉ thổ địa mới biết\",\"url\":\"https://vinpearl.com/vi/an-sach-11-quan-ngon-pho-am-thuc-vinh-khanh-chi-tho-dia-moi-biet\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"MICHELIN Guide\",\"title\":\"Ốc Oanh\",\"url\":\"https://guide.michelin.com/en/ho-chi-minh/ho-chi-minh_2978179/restaurant/oc-oanh\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
                columns: new[] { "created_at", "is_active", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, 10.760856, 106.704643, "[{\"name\":\"MIA.vn\",\"title\":\"Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4\",\"url\":\"https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"),
                columns: new[] { "created_at", "description", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Con phố nổi tiếng với ốc và hải sản, sôi động từ chiều đến khuya.", "[{\"name\":\"VOH\",\"title\":\"Phố ốc Vĩnh Khánh vào danh sách 31 con đường hấp dẫn nhất thế giới 2025\",\"url\":\"https://voh.com.vn/du-lich/pho-oc-vinh-khanh-vao-danh-sach-31-con-duong-hap-dan-nhat-the-gioi-2025-639090.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Tuổi Trẻ\",\"title\":\"Phố ẩm thực Vĩnh Khánh nhộn nhịp ngày cuối tuần\",\"url\":\"https://tuoitre.vn/pho-am-thuc-vinh-khanh-nhon-nhip-ngay-cuoi-tuan-20180331202940493.htm\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/32587472\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("97076944-e23c-593b-9465-879238695de6"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Saigon Central Post Office\",\"url\":\"https://en.wikipedia.org/wiki/Saigon_Central_Post_Office\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/39514793\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("98746c51-5519-5c15-9218-640a6dd9d6d3"),
                column: "sources",
                value: "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"The Municipal Theatre\",\"url\":\"https://historicvietnam.com/the-municipal-theatre\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Opera House\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Opera_House\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/801710792\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "trigger_radius_meters", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.77253, 106.698037, "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Bến Thành Market\",\"url\":\"https://en.wikipedia.org/wiki/B%E1%BA%BFn_Th%C3%A0nh_Market\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/39514795\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", 110, new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
                columns: new[] { "created_at", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Museum of Ho Chi Minh City\",\"url\":\"https://en.wikipedia.org/wiki/Museum_of_Ho_Chi_Minh_City\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/802105071\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.760835, 106.706738, "[{\"name\":\"Wanderlog\",\"title\":\"Bún Thịt Nướng Cô Nga - Vĩnh Khánh\",\"url\":\"https://wanderlog.com/place/details/6344354\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/node/13555998781\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"),
                columns: new[] { "created_at", "is_active", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "[{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/node/2954494133\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]", new DateTimeOffset(new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("02d083fe-d02b-52e2-a8b3-716633126004"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("2cf502a5-e369-51d5-9ab4-dedbc8242cb4"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("32618119-1606-5971-838d-9597a5dc78d4"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("6b40ba30-b364-53ad-8a34-41f356cb6ea6"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("6d5d171d-b4a3-55a2-a7b5-925fc3b5fee2"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("6dd8ed55-f813-5374-b635-77859caeeb19"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("6e23ccd8-6d4c-51fa-a850-4beff20cf7ab"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("a114820e-2765-5975-aa32-1b963985bdec"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("a3c8c70b-ab2f-5647-bbfc-b2be096842ef"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("a752d5e6-2f17-5e81-ab47-4b07ebf5db86"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("af680f55-49c1-5052-b72e-1a1f8fe67b34"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("cfceb8e9-169a-5382-a45c-c143662ee4f5"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("ebc22099-cd8a-5e83-a5be-92b40bdac78a"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("f11931f8-0d7e-5342-8bb8-8b83a267c2b4"));

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("0516cb1c-dceb-5559-8a0c-41ca31bf858a"),
                column: "tts_content",
                value: "Bạn đang ở đầu phố ẩm thực Vĩnh Khánh, phía đường Bến Vân Đồn. Con phố dài khoảng một cây số, chạy đến đường Tôn Đản, và được thành phố quy hoạch thành phố ẩm thực vào năm 2018. Nơi đây nổi tiếng nhất với ốc và hải sản. Năm 2025, tạp chí Time Out xếp Vĩnh Khánh thứ mười trong danh sách những con đường thú vị nhất thế giới. Phố đông nhất vào buổi tối.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("23fc3a3b-8670-5405-b913-dd0bbee54a30"),
                column: "tts_content",
                value: "Bạn đang ở gần Ốc Oanh, số 534 Vĩnh Khánh. Quán đã mở hơn hai mươi năm và có tên trong cẩm nang Michelin. Món được nhiều khách gọi là càng ghẹ rang muối ớt, sò điệp nướng mỡ hành và ốc hương. Quán mở từ đầu giờ chiều đến khuya và thường đông nhất sau bảy giờ tối.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("29809e23-b23e-5f8a-96eb-d5c22d7a0535"),
                column: "tts_content",
                value: "You are near Bun Thit Nuong Co Nga, at 14 Vinh Khanh Street. A bowl of rice noodles comes with grilled pork, fried spring rolls, fresh herbs and pickles. To try a bit of everything, ask for the special bowl.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7"),
                column: "tts_content",
                value: "You are at Tao Dan Park, one of the largest green spaces in the city centre. In the morning, many locals come here to walk, exercise and drink coffee under the tall old trees.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("606e6b10-ea57-5f32-920c-308cafe29bef"),
                column: "tts_content",
                value: "You are near Oc Oanh, at 534 Vinh Khanh Street. It has been open for more than twenty years and is listed in the Michelin Guide. Many guests order crab claws with chilli salt, scallops grilled with spring onion oil, and sweet snails. It opens from early afternoon until late, and is usually busiest after seven in the evening.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("70252850-740d-5b59-9dc4-f8af43fc1fc0"),
                column: "tts_content",
                value: "Bạn đang ở gần quán Bún thịt nướng Cô Nga, số 14 Vĩnh Khánh. Tô bún có thịt nướng, chả giò, rau thơm và đồ chua. Nếu muốn ăn mỗi thứ một ít, bạn hãy gọi tô đặc biệt.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("73bee01c-ea97-5b88-b4d8-678e95a8e48f"),
                column: "tts_content",
                value: "You are near Oc Vu, at 37 Vinh Khanh Street. It serves many dishes of snails, clams, scallops and crab. Popular choices are mud creeper snails in coconut milk, scallops grilled with spring onion oil, and salt-roasted crab claws.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("826e21d1-7812-54d1-a5c0-dd33d1bb41a5"),
                column: "tts_content",
                value: "Bạn đang ở gần quán Ốc Vũ, số 37 Vĩnh Khánh. Quán có nhiều món ốc, nghêu, sò và cua. Những món hay được nhắc đến là ốc len xào dừa, sò điệp nướng mỡ hành và càng ghẹ rang muối.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("89e2df85-41df-549b-8b9f-c97a8f3d9d12"),
                column: "tts_content",
                value: "You are at the start of Vinh Khanh Food Street, on the Ben Van Don side. The street runs for about one kilometre to Ton Dan Street, and the city made it a food street in 2018. It is best known for snails and seafood. In 2025, Time Out magazine ranked it tenth among the coolest streets in the world. It is busiest in the evening.");

            migrationBuilder.UpdateData(
                table: "poi_audios",
                keyColumn: "id",
                keyValue: new Guid("9173b7b9-9537-536f-bb4d-8dcc0866e0d0"),
                column: "tts_content",
                value: "Bạn đang ở Công viên Tao Đàn, một trong những khoảng xanh lớn ở trung tâm thành phố. Buổi sáng, nhiều người dân đến đây đi bộ, tập thể dục và uống cà phê dưới những hàng cây cổ thụ.");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
                columns: new[] { "created_at", "description", "is_active", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc ở số 383 Vĩnh Khánh, khởi đầu từ một xe ốc nhỏ.", true, 10.761685, 106.702364, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.761393, 106.70269500000001, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.7798, 106.699, "[]", new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("5807657e-240d-42cb-b6e8-b46fd35652ce"),
                columns: new[] { "created_at", "description", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Công viên xanh phù hợp cho đi bộ và thư giãn.", "[]", new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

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
                columns: new[] { "created_at", "description", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quán ốc hơn hai mươi năm tuổi ở số 534 Vĩnh Khánh, có tên trong cẩm nang Michelin.", 10.760994, 106.703174, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
                columns: new[] { "created_at", "is_active", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 10.761118, 106.705416, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("91f6b815-2206-532a-8ccf-09a5bbc21843"),
                columns: new[] { "created_at", "description", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Con phố dài khoảng một cây số với nhiều quán ốc và hải sản, đông nhất vào buổi tối.", "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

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
                columns: new[] { "created_at", "latitude", "longitude", "sources", "trigger_radius_meters", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.772, 106.6983, "[]", 80, new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
                columns: new[] { "created_at", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "[]", new DateTimeOffset(new DateTime(2026, 4, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
                columns: new[] { "created_at", "latitude", "longitude", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10.760789000000001, 106.706806, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("dacaea97-3acd-599f-8913-193a2acf6f30"),
                columns: new[] { "created_at", "is_active", "sources", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "[]", new DateTimeOffset(new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });
        }
    }
}
