using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGuide.Cms.Migrations
{
    /// <inheritdoc />
    public partial class MoreCentreStories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "poi_stories",
                columns: new[] { "id", "order_index", "poi_id", "sources", "texts" },
                values: new object[,]
                {
                    { new Guid("019cdb7d-3f92-5214-a799-5167e06ae82f"), 3, new Guid("94e395f5-92b3-5a2e-85c2-cd1fc7140366"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Rex Hotel\",\"url\":\"https://en.wikipedia.org/wiki/Rex_Hotel\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Saigoneer\",\"title\":\"Icons of Old Saigon: Établissements Bainier Auto Hall\",\"url\":\"https://saigoneer.com/saigon-heritage/3697-icons-of-old-saigon-etablissements-bainier-auto-hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Góc phố từng bán xe hơi\",\"script\":\"Hãy tìm khách sạn Rex, ở góc Nguyễn Huệ và Lê Lợi. Năm 1927, góc này là một phòng trưng bày xe hơi. Chủ là ông Bainier, người bán xe Citroën ở Đông Dương. Về sau, vợ chồng ông Ưng Thi biến nơi đây thành khu Rex, có rạp chiếu phim và phòng khiêu vũ. Các nguồn kể không giống nhau: nhà nghiên cứu Tim Doling nói nhà cũ bị dỡ đi xây lại, còn Wikipedia nói nó được sửa sang. Trong chiến tranh, quân đội Mỹ họp báo hằng ngày tại Rex. Nhiều phóng viên thấy các sĩ quan lạc quan quá mức, nên họ đặt cho buổi họp một cái tên mỉa mai: trò hề lúc năm giờ.\"},{\"languageCode\":\"en\",\"title\":\"The corner that used to sell cars\",\"script\":\"Look for the Rex Hotel, on the corner of Nguyen Hue and Le Loi. In 1927 this corner was a car showroom. It belonged to Mr Bainier, who sold Citroën cars in Indochina. Later Mr and Mrs Ung Thi turned the place into the Rex, with cinemas and a dance hall. The sources do not agree on how: the historian Tim Doling says the old building was pulled down, while Wikipedia says it was renovated. During the war the American military held its daily press conference at the Rex. Many reporters found the officers far too optimistic, so they gave the event a mocking name: the Five O'Clock Follies.\"}]" },
                    { new Guid("08ffdb8c-6b2d-5953-8a8d-a1deaf7b06d4"), 2, new Guid("3933356b-12be-5f20-81bc-773dd38408f1"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Hotel Continental Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Hotel_Continental_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Famous Hotels\",\"title\":\"Continental Saigon\",\"url\":\"https://famoushotels.org/hotels/continental-saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Ông công tước, người đảo Corse và phòng 37\",\"script\":\"Khách sạn này đổi chủ nhiều lần, và mỗi người chủ là một câu chuyện. Người xây nó, ông Pierre Cazeau, vốn làm đồ gia dụng và vật liệu xây dựng. Năm 1878, ông bắt đầu dựng khách sạn, để người Pháp vừa qua chuyến tàu biển dài có chỗ nghỉ sang trọng như ở quê nhà. Năm 1911, khách sạn được bán cho một công tước, ông Montpensier. Đến năm 1930, chủ mới là Mathieu Franchini, người đảo Corse, bị đồn là dân giang hồ. Sau ông, con trai ông là Philippe nối nghiệp. Rồi năm 1975, trong những ngày cuối của chiến tranh, nhà báo Mỹ Hunter Thompson ở phòng 37 để viết về Sài Gòn.\"},{\"languageCode\":\"en\",\"title\":\"A duke, a Corsican and room 37\",\"script\":\"This hotel has changed hands many times, and every owner is a story. The man who built it, Pierre Cazeau, made household goods and building materials. In 1878 he began the hotel, so that French travellers could rest in the style of home after a long sea voyage. In 1911 it was sold to a duke, Montpensier. In 1930 the new owner was Mathieu Franchini, a Corsican who was rumoured to be a gangster. His son Philippe ran the hotel after him. Then, in the last days of the war in 1975, the American journalist Hunter Thompson stayed in room 37 to write about Saigon.\"}]" },
                    { new Guid("606e4802-e576-5b4b-bf24-86e1533df99a"), 3, new Guid("6e885a0f-7f5e-5873-9063-32bb355f783b"), "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Hall\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress\",\"title\":\"Kiến trúc đa văn hóa trong công trình 110 tuổi của Sài Gòn\",\"url\":\"https://vnexpress.net/kien-truc-da-van-hoa-trong-cong-trinh-110-tuoi-cua-sai-gon-3910549.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Người phụ nữ đeo quá nhiều trang sức\",\"script\":\"Bạn thấy tòa nhà này đẹp hay rườm rà? Lúc mới xong, nhiều người Việt không hề thích nó. Họ bực vì tiền xây quá tốn, một triệu rưỡi franc. Báo chí trong thành phố chê tòa nhà lố bịch, kém thẩm mỹ, còn tượng trên mặt tiền thì người xem chẳng hiểu muốn nói gì. Kiến trúc sư lấy cảm hứng từ tòa thị chính Paris, rồi gom vào đây đủ kiểu trang trí của châu Âu. Vì vậy nó từng bị ví như một người phụ nữ đeo quá nhiều trang sức. Hơn một trăm năm sau, chính tòa nhà bị chê ấy lại là nơi người ta đứng chụp ảnh. Lần đầu tiên nó mở cửa cho công chúng vào xem là dịp 30 tháng 4 năm 2023.\"},{\"languageCode\":\"en\",\"title\":\"The lady with too much jewellery\",\"script\":\"Do you find this building beautiful, or overdone? When it was new, many Vietnamese people did not like it at all. They were annoyed by the cost, one and a half million francs. The local press called it grotesque and in bad taste, and few could tell what the statues on the front were meant to say. The architect took the idea from the city hall of Paris and added decoration in many European styles. So it was once compared to a woman wearing too much jewellery. More than a hundred years later, the building they mocked is where people stop to take photos. It first opened to the public at the end of April 2023.\"}]" },
                    { new Guid("8ba9f3f8-9c14-5939-8bf8-990bb84cdd16"), 3, new Guid("b14350c2-9d7a-59a0-badd-a8551735b4cc"), "[{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"Saigon Waterworks tower\",\"url\":\"https://historicvietnam.com/saigon-waterworks-tower\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Saigoneer\",\"title\":\"From Vauban Citadel to Modernist Icon: The History of Hồ Con Rùa\",\"url\":\"https://saigoneer.com/saigon-heritage/26145-from-vauban-citadel-to-modernist-icon-the-history-of-h%E1%BB%93-con-r%C3%B9a-turtle-lake\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Turtle Lake (Ho Chi Minh City)\",\"url\":\"https://en.wikipedia.org/wiki/Turtle_Lake_(Ho_Chi_Minh_City)\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Nơi cả thành phố lấy nước\",\"script\":\"Trước khi có hồ, đây là nơi Sài Gòn lấy nước uống. Theo nhà nghiên cứu Tim Doling, năm 1877, khi đào móng Nhà thờ Đức Bà, thợ gặp một mạch nước ngầm sâu dưới đất. Người Pháp bèn xây một tháp nước ở vòng xoay này, dùng máy hơi nước để bơm. Về ngày hoàn thành, các nguồn không khớp nhau: ông Doling ghi đầu năm 1882, còn Wikipedia ghi năm 1878. Theo trang Saigoneer, dưới lòng đất còn có một hầm lọc dài một trăm hai mươi mét, nằm ngay bên dưới hồ bây giờ. Rồi thành phố đông lên, tháp không đủ nước cho mọi người. Đầu những năm 1920, khi có nhà máy nước mới, tháp bị dỡ bỏ.\"},{\"languageCode\":\"en\",\"title\":\"Where the whole city got its water\",\"script\":\"Before there was a lake, this was where Saigon got its drinking water. According to the historian Tim Doling, workers digging the foundations of Notre-Dame Cathedral in 1877 struck water deep underground. So the French built a water tower at this roundabout, with a steam engine to pump. The sources do not agree on when it was finished: Doling says early 1882, Wikipedia says 1878. According to Saigoneer there was also a filtering chamber below ground, one hundred and twenty metres long, right under today's lake. Then the city grew, and the tower could no longer supply everyone. In the early 1920s, when a new waterworks was ready, it was taken down.\"}]" },
                    { new Guid("fa5018b5-8c56-5fd3-a205-dc55c773ff0a"), 3, new Guid("df4602d3-e78b-5782-9989-7790e997320b"), "[{\"name\":\"VietnamPlus\",\"title\":\"Bức tranh 'Vườn xuân Trung Nam Bắc' bị hư hỏng do công tác vệ sinh?\",\"url\":\"https://www.vietnamplus.vn/buc-tranh-vuon-xuan-trung-nam-bac-bi-hu-hong-do-cong-tac-ve-sinh-post565758.vnp\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VietNamNet\",\"title\":\"Lacquer masterpiece damaged by improper cleaning: experts\",\"url\":\"https://vietnamnet.vn/en/lacquer-masterpiece-damaged-by-improper-cleaning-experts-528594.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"}]", "[{\"languageCode\":\"vi\",\"title\":\"Bức tranh vẽ suốt hai mươi năm\",\"script\":\"Tác phẩm nổi tiếng nhất của bảo tàng là một bức sơn mài khổ lớn: Vườn xuân Trung Nam Bắc. Họa sĩ Nguyễn Gia Trí bắt đầu vẽ năm 1969, và đến năm 1989 mới xong, tròn hai mươi năm. Năm 1991, thành phố mua bức tranh với giá một trăm nghìn đô la Mỹ rồi trao cho bảo tàng. Sau này tranh được công nhận là bảo vật quốc gia. Rồi đến một chuyện buồn: năm 2019, báo chí đưa tin tranh bị hư hại vì một lần làm vệ sinh. Theo báo cáo của các chuyên gia, người ta đã dùng nước rửa chén và giấy nhám, làm hỏng lớp sơn bên ngoài. Trước khi vào xem, bạn nên hỏi nhân viên xem tranh có đang được trưng bày không.\"},{\"languageCode\":\"en\",\"title\":\"The painting that took twenty years\",\"script\":\"The museum's most famous work is a large lacquer painting called Spring Garden of the Centre, South and North. The artist Nguyen Gia Tri began it in 1969 and finished it only in 1989, twenty years later. In 1991 the city bought it for one hundred thousand US dollars and gave it to the museum. Later it was named a national treasure. Then came a sad chapter: in 2019 the press reported that it had been damaged by a cleaning. According to the experts' report, washing-up liquid and sandpaper were used, and the outer lacquer was spoiled. Before you go in, ask the staff whether the painting is on display.\"}]" }
                });

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("3933356b-12be-5f20-81bc-773dd38408f1"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Hotel Continental Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Hotel_Continental_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Famous Hotels\",\"title\":\"Continental Saigon\",\"url\":\"https://famoushotels.org/hotels/continental-saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/relation/2204742\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("6e885a0f-7f5e-5873-9063-32bb355f783b"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Hall\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Augustus in Saigon (Đại học Trier)\",\"title\":\"Ho Chi Minh City Hall\",\"url\":\"https://augustusinsaigon.uni-trier.de/exhibits/show/architecture/ho-chi-minh-city-hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress International\",\"title\":\"Multicultural splendor of centenarian HCMC landmark\",\"url\":\"https://e.vnexpress.net/photo/places/multicultural-splendor-of-centenarian-hcmc-landmark-4193620.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress\",\"title\":\"Kiến trúc đa văn hóa trong công trình 110 tuổi của Sài Gòn\",\"url\":\"https://vnexpress.net/kien-truc-da-van-hoa-trong-cong-trinh-110-tuoi-cua-sai-gon-3910549.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/341504305\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("94e395f5-92b3-5a2e-85c2-cd1fc7140366"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Nguyễn Huệ Boulevard\",\"url\":\"https://en.wikipedia.org/wiki/Nguy%E1%BB%85n_Hu%E1%BB%87_Boulevard\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Rex Hotel\",\"url\":\"https://en.wikipedia.org/wiki/Rex_Hotel\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Saigoneer\",\"title\":\"Icons of Old Saigon: Établissements Bainier Auto Hall\",\"url\":\"https://saigoneer.com/saigon-heritage/3697-icons-of-old-saigon-etablissements-bainier-auto-hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/relation/4851995\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("b14350c2-9d7a-59a0-badd-a8551735b4cc"),
                column: "sources",
                value: "[{\"name\":\"Saigoneer\",\"title\":\"From Vauban Citadel to Modernist Icon: The History of Hồ Con Rùa\",\"url\":\"https://saigoneer.com/saigon-heritage/26145-from-vauban-citadel-to-modernist-icon-the-history-of-h%E1%BB%93-con-r%C3%B9a-turtle-lake\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Tuổi Trẻ\",\"title\":\"Sài Gòn, những vòng xoay ký ức, kỳ 9: Hồ Con Rùa\",\"url\":\"https://tuoitre.vn/sai-gon-nhung-vong-xoay-ky-uc-ky-9-ho-con-rua-chien-tranh-va-hoa-hong-tinh-yeu-202110181011457.htm\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Turtle Lake (Ho Chi Minh City)\",\"url\":\"https://en.wikipedia.org/wiki/Turtle_Lake_(Ho_Chi_Minh_City)\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Historic Vietnam (Tim Doling)\",\"title\":\"Saigon Waterworks tower\",\"url\":\"https://historicvietnam.com/saigon-waterworks-tower\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/465070593\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("df4602d3-e78b-5782-9989-7790e997320b"),
                column: "sources",
                value: "[{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"The life story of Hui Bon Hoa, fondly known as Uncle Hỏa\",\"url\":\"https://thesmartlocal.com/vietnam/hui-bon-hoa/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Museum of Fine Arts\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Museum_of_Fine_Arts\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"Debunking the myths surrounding the ghost of the Hứa family\",\"url\":\"https://thesmartlocal.com/vietnam/ghost-of-hua-family/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"Ho Chi Minh City Fine Arts Museum, the mansion of Hui Bon Hoa\",\"url\":\"https://thesmartlocal.com/vietnam/hcmc-city-fine-arts-museum/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VietnamPlus\",\"title\":\"Bức tranh 'Vườn xuân Trung Nam Bắc' bị hư hỏng do công tác vệ sinh?\",\"url\":\"https://www.vietnamplus.vn/buc-tranh-vuon-xuan-trung-nam-bac-bi-hu-hong-do-cong-tac-ve-sinh-post565758.vnp\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VietNamNet\",\"title\":\"Lacquer masterpiece damaged by improper cleaning: experts\",\"url\":\"https://vietnamnet.vn/en/lacquer-masterpiece-damaged-by-improper-cleaning-experts-528594.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/802157425\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("019cdb7d-3f92-5214-a799-5167e06ae82f"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("08ffdb8c-6b2d-5953-8a8d-a1deaf7b06d4"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("606e4802-e576-5b4b-bf24-86e1533df99a"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("8ba9f3f8-9c14-5939-8bf8-990bb84cdd16"));

            migrationBuilder.DeleteData(
                table: "poi_stories",
                keyColumn: "id",
                keyValue: new Guid("fa5018b5-8c56-5fd3-a205-dc55c773ff0a"));

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("3933356b-12be-5f20-81bc-773dd38408f1"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Hotel Continental Saigon\",\"url\":\"https://en.wikipedia.org/wiki/Hotel_Continental_Saigon\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/relation/2204742\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("6e885a0f-7f5e-5873-9063-32bb355f783b"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Hall\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Augustus in Saigon (Đại học Trier)\",\"title\":\"Ho Chi Minh City Hall\",\"url\":\"https://augustusinsaigon.uni-trier.de/exhibits/show/architecture/ho-chi-minh-city-hall\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"VnExpress International\",\"title\":\"Multicultural splendor of centenarian HCMC landmark\",\"url\":\"https://e.vnexpress.net/photo/places/multicultural-splendor-of-centenarian-hcmc-landmark-4193620.html\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/341504305\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("94e395f5-92b3-5a2e-85c2-cd1fc7140366"),
                column: "sources",
                value: "[{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Nguyễn Huệ Boulevard\",\"url\":\"https://en.wikipedia.org/wiki/Nguy%E1%BB%85n_Hu%E1%BB%87_Boulevard\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/relation/4851995\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("b14350c2-9d7a-59a0-badd-a8551735b4cc"),
                column: "sources",
                value: "[{\"name\":\"Saigoneer\",\"title\":\"From Vauban Citadel to Modernist Icon: The History of Hồ Con Rùa\",\"url\":\"https://saigoneer.com/saigon-heritage/26145-from-vauban-citadel-to-modernist-icon-the-history-of-h%E1%BB%93-con-r%C3%B9a-turtle-lake\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Tuổi Trẻ\",\"title\":\"Sài Gòn, những vòng xoay ký ức, kỳ 9: Hồ Con Rùa\",\"url\":\"https://tuoitre.vn/sai-gon-nhung-vong-xoay-ky-uc-ky-9-ho-con-rua-chien-tranh-va-hoa-hong-tinh-yeu-202110181011457.htm\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Turtle Lake (Ho Chi Minh City)\",\"url\":\"https://en.wikipedia.org/wiki/Turtle_Lake_(Ho_Chi_Minh_City)\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/465070593\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");

            migrationBuilder.UpdateData(
                table: "pois",
                keyColumn: "id",
                keyValue: new Guid("df4602d3-e78b-5782-9989-7790e997320b"),
                column: "sources",
                value: "[{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"The life story of Hui Bon Hoa, fondly known as Uncle Hỏa\",\"url\":\"https://thesmartlocal.com/vietnam/hui-bon-hoa/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"Wikipedia (CC BY-SA 4.0)\",\"title\":\"Ho Chi Minh City Museum of Fine Arts\",\"url\":\"https://en.wikipedia.org/wiki/Ho_Chi_Minh_City_Museum_of_Fine_Arts\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"Debunking the myths surrounding the ghost of the Hứa family\",\"url\":\"https://thesmartlocal.com/vietnam/ghost-of-hua-family/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"TheSmartLocal Vietnam\",\"title\":\"Ho Chi Minh City Fine Arts Museum, the mansion of Hui Bon Hoa\",\"url\":\"https://thesmartlocal.com/vietnam/hcmc-city-fine-arts-museum/\",\"accessedOn\":\"2026-12-28\",\"use\":\"content\"},{\"name\":\"OpenStreetMap\",\"title\":\"© OpenStreetMap contributors (ODbL)\",\"url\":\"https://www.openstreetmap.org/way/802157425\",\"accessedOn\":\"2026-12-28\",\"use\":\"location\"}]");
        }
    }
}
