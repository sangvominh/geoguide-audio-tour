using GeoGuide.Cms.Models;
using static GeoGuide.Cms.Data.Seed.SourceSeedData;

namespace GeoGuide.Cms.Data.Seed;

public static partial class PoiStorySeedData
{
    private static PoiStory[] GiaLongBuilding()
    {
        const string poi = "6b73c26e-389f-5854-9058-e237a902bd7a";
        return
        [
            Story("caef4b4b-0994-5ad6-9321-aebc805c8133", poi, 1,
                "Bức ảnh ai cũng tưởng là đại sứ quán",
                "Đây là tòa nhà số 22 Lý Tự Trọng. Có thể bạn đã thấy nóc nhà này rồi: một chiếc trực thăng đậu trên mái, một hàng người leo thang chen nhau lên. Bức ảnh chụp ngày 29 tháng 4 năm 1975, và nhiều nơi trên thế giới ghi đó là Đại sứ quán Mỹ. Thật ra không phải. Đây là chung cư Pittman, nơi ở của nhân viên cơ quan viện trợ Mỹ, còn tầng trên cùng dành cho một quan chức CIA. Người chụp, ông Hubert van Es, đã ghi chú thích đúng. Nhưng văn phòng hãng tin ở Tokyo sửa lại, và ông đính chính mãi không được.",
                "The photograph everyone gets wrong",
                "This is number 22 Ly Tu Trong Street. You may have seen its roof before: a helicopter on top, and a line of people climbing a ladder towards it. The picture was taken on the twenty-ninth of April 1975, and it was widely said to show the American embassy. It did not. This was the Pittman Apartments, home to staff of the American aid agency, with the top floor kept for a senior CIA officer. The photographer, Hubert van Es, wrote the correct caption. But his agency's office in Tokyo changed it, and he never managed to have it put right.",
                Wikipedia("22 Gia Long Street", "22_Gia_Long_Street", SecondRound),
                Wikipedia("Hubert van Es", "Hubert_van_Es", SecondRound)),
            Story("8ae22176-3cc5-597a-8cb7-92fee92bf252", poi, 2,
                "Mười tấm phim trên nóc nhà",
                "Hôm đó, từ xa, ông van Es thấy khoảng hai ba chục người trên nóc nhà này. Một người Mỹ mặc thường phục đứng trên đầu thang, kéo từng người lên và đẩy vào trực thăng. Loại máy bay ấy được khuyến cáo chở tối đa tám người. Nó cất cánh với mười hai hay mười bốn. Những người ở lại chờ nhiều giờ, mong có chuyến nữa, nhưng không có chuyến nào. Ông chụp khoảng mười tấm, rồi vội về phòng tối để kịp gửi ảnh sang Tokyo lúc năm giờ chiều. Hôm sau, chiến tranh kết thúc.",
                "Ten frames of a rooftop",
                "That day, from a distance, van Es saw twenty or thirty people on this roof. An American in civilian clothes stood at the top of the ladder, pulling people up and pushing them into the helicopter. Eight was the recommended maximum for that model. It took off with twelve or fourteen. Those who were left waited for hours, hoping for another helicopter, but none came. He took about ten frames, then hurried back to the darkroom, in time to send a print to Tokyo at five in the afternoon. The next day the war was over.",
                Wikipedia("Hubert van Es", "Hubert_van_Es", SecondRound)),
            Story("250125d5-cc4c-5b61-86c7-84ec6e96a0f3", poi, 3,
                "Từ tên vua đến tên chàng trai mười bảy tuổi",
                "Con đường này từng mang tên Gia Long, vị vua lên ngôi năm 1802. Sau năm 1975, nó được đổi thành Lý Tự Trọng, tên một chiến sĩ cộng sản bị người Pháp xử tử khi mới mười bảy tuổi. Còn sân thượng nổi tiếng kia thì khách có thể lên xem. Theo Wikipedia, bạn đi thang máy lên tầng chín, và hồi tháng 6 năm 2026, giá vào là một trăm nghìn đồng. Chiếc trực thăng trong bức ảnh đậu ngay trên nóc buồng thang máy.",
                "From an emperor to a boy of seventeen",
                "This street used to be named after Gia Long, the emperor who took the throne in 1802. After 1975 it became Ly Tu Trong Street, after a young communist whom the French executed when he was only seventeen. As for the famous roof, visitors can go up to see it. According to Wikipedia you take the lift to the ninth floor, and in June 2026 the price was one hundred thousand dong. In the photograph the helicopter stands right on top of the lift shaft.",
                Wikipedia("22 Gia Long Street", "22_Gia_Long_Street", SecondRound))
        ];
    }

    private static PoiStory[] RexHotel()
    {
        const string poi = "c377114c-d00f-53b6-96ec-6f744326e078";
        return
        [
            Story("d7c1c462-2136-5bc8-9c69-88180ca6bd8c", poi, 1,
                "Trò hề lúc năm giờ",
                "Đây là khách sạn Rex. Trong chiến tranh, chiều nào quân đội Mỹ cũng họp báo ở đây, kể lại trận đánh trong ngày. Các phóng viên nghe nhiều đến mức không còn tin, và đặt cho buổi họp một biệt danh: Trò hề lúc năm giờ. Thật ra họp báo bắt đầu lúc bốn giờ bốn mươi lăm. Có phóng viên gọi đó là vở bi hài kịch diễn lâu nhất Đông Nam Á. Người thì nói đùa cay đắng, người thì lớn tiếng cãi với sĩ quan. Buổi cuối cùng diễn ra ngày 27 tháng 1 năm 1973, đúng ngày Hiệp định Paris có hiệu lực.",
                "The Five O'Clock Follies",
                "This is the Rex Hotel. During the war the American military held a press briefing here every afternoon, to describe the day's fighting. The reporters heard so much that they stopped believing it, and gave the briefing a nickname: the Five O'Clock Follies. In fact it began at a quarter to five. One journalist called it the longest-playing tragicomedy in Southeast Asia. Some made bitter jokes, others shouted at the officers. The last briefing was held on the twenty-seventh of January 1973, the very day the Paris peace agreement came into force.",
                Wikipedia("Five O'Clock Follies", "Five_O%27Clock_Follies", SecondRound),
                Wikipedia("Rex Hotel", "Rex_Hotel", SecondRound)),
            Story("caf79811-3893-5e1d-a6a9-6ce225884dc1", poi, 2,
                "Ba rạp chiếu phim dưới một mái nhà",
                "Trước khi nổi tiếng vì họp báo, nơi này là chỗ đi chơi. Từ năm 1959, vợ chồng ông bà Ưng Thi biến một tòa nhà bán xe hơi cũ thành khu giải trí Rex. Ở đây có ba rạp chiếu phim, nhà hàng tự chọn, vũ trường và cả thư viện. Rạp lớn chứa được một nghìn hai trăm khách, có máy lạnh, âm thanh nổi và màn ảnh rộng một trăm năm mươi mét vuông, thuộc loại hiện đại nhất thời đó.",
                "Three cinemas under one roof",
                "Before it was famous for briefings, this was a place to have fun. From 1959 Mr and Mrs Ung Thi turned an old car showroom into the Rex Complex. It had three cinemas, a cafeteria, a dance hall and even a library. The main cinema held up to twelve hundred people and offered air conditioning, stereo sound and a screen of one hundred and fifty square metres, among the most modern of its day.",
                Wikipedia("Rex Hotel", "Rex_Hotel", SecondRound)),
            Story("31c8ab45-d219-5d16-bc35-6f9524d104dd", poi, 3,
                "Những vị khách đầu tiên",
                "Những vị khách đầu tiên của khách sạn này không phải khách du lịch. Năm 1961, khi tòa nhà còn đang hoàn thiện, bốn trăm lính Mỹ đã dọn vào ở. Tầng trệt khi ấy có thư viện Abraham Lincoln của Trung tâm Văn hóa Mỹ. Quán rượu trên sân thượng trở thành chỗ quen của sĩ quan và phóng viên chiến trường. Sau chiến tranh, năm 1976, nơi này đổi tên thành khách sạn Bến Thành. Mười năm sau, cái tên Rex trở lại. Chỗ thư viện ngày xưa bây giờ là dãy cửa hàng thời trang hạng sang.",
                "The first guests",
                "The first guests of this hotel were not tourists. In 1961, while the building was still being finished, four hundred American soldiers moved in. On the ground floor was the Abraham Lincoln Library of the American Culture Centre. The rooftop bar became a favourite of officers and war correspondents. After the war, in 1976, the place was renamed the Ben Thanh Hotel. Ten years later the name Rex came back. Where the library used to be there is now a row of luxury fashion shops.",
                Wikipedia("Rex Hotel", "Rex_Hotel", SecondRound))
        ];
    }

    private static PoiStory[] CaravelleHotel()
    {
        const string poi = "4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3";
        return
        [
            Story("1f7737c1-35dc-5524-8142-37e8f3fb4d4e", poi, 1,
                "Khách sạn mang tên máy bay",
                "Đây là khách sạn Caravelle. Cái tên không lấy từ một con người hay một vùng đất, mà từ một chiếc máy bay phản lực của hãng Air France, chủ khách sạn lúc bấy giờ. Trước đó, góc phố này là Café de la Terrasse, một trong những quán cà phê đầu tiên và nổi tiếng nhất Sài Gòn. Khách sạn mở cửa đúng đêm Giáng sinh năm 1959. Khi ấy, nó là tòa nhà cao nhất và hiện đại nhất thành phố, có cẩm thạch Ý, kính chống đạn và máy phát điện riêng. Mà nó chỉ cao mười tầng.",
                "The hotel named after an aeroplane",
                "This is the Caravelle Hotel. Its name comes not from a person or a place, but from a jet airliner flown by Air France, which owned the hotel at the time. Before that, this corner was the Café de la Terrasse, one of the first and most famous cafés in Saigon. The hotel opened on Christmas Eve 1959. It was then the tallest and most modern building in the city, with Italian marble, bullet-proof glass and its own generator. And it was only ten storeys high.",
                Wikipedia("Caravelle Hotel", "Caravelle_Hotel", SecondRound)),
            Story("96efdab6-6e85-5317-9b09-089c6874cafa", poi, 2,
                "Quả bom ở phòng 514",
                "Trong chiến tranh, khách sạn này đầy nhà báo. Ba hãng truyền hình lớn của Mỹ, NBC, ABC và CBS, đều đặt văn phòng ở đây, cùng với đại sứ quán Úc và New Zealand. Gần trưa ngày 25 tháng 8 năm 1964, một quả bom nổ trong phòng 514, đúng tầng có nhiều phóng viên nước ngoài ở. Chín phòng hư hại, kính xe dưới đường vỡ tung, một số người bị thương. Nhưng không ai chết. Lúc đó, các phóng viên ở tầng ấy đều đang ra ngoài săn tin.",
                "The bomb in room 514",
                "During the war this hotel was full of journalists. The three big American networks, NBC, ABC and CBS, all had their offices here, as did the embassies of Australia and New Zealand. Late in the morning of the twenty-fifth of August 1964 a bomb went off in room 514, on a floor where many foreign reporters lived. Nine rooms were damaged, car windows in the street were blown out, and a number of people were hurt. But nobody died. The journalists on that floor were all out, looking for news.",
                Wikipedia("Caravelle Hotel", "Caravelle_Hotel", SecondRound)),
            Story("de4c5ffa-55de-56cf-be5d-a61f51c0e594", poi, 3,
                "Mười tám chữ ký",
                "Tháng 4 năm 1960, mười tám chính khách họp báo tại khách sạn này. Họ đều chống cộng, và mười một người từng làm bộ trưởng. Nhưng hôm ấy, họ phê phán chính tổng thống của mình, ông Ngô Đình Diệm. Họ yêu cầu ông cho dân nhiều tự do hơn, sửa đổi bộ máy và chấp nhận có phe đối lập. Vì được công bố ở đây, bản tuyên bố được gọi là Tuyên ngôn Caravelle. Vài tháng sau, một cuộc đảo chính nổ ra và thất bại. Sau đó, phần lớn trong số mười tám người bị bắt.",
                "Eighteen signatures",
                "In April 1960 eighteen politicians held a press conference in this hotel. All of them were anti-communists, and eleven had been cabinet ministers. But that day they criticised their own president, Ngo Dinh Diem. They asked him to allow more freedom, to reform the administration and to accept an opposition. Because it was presented here, their statement became known as the Caravelle Manifesto. A few months later a coup was attempted and failed. After that, most of the eighteen were arrested.",
                Wikipedia("Caravelle Manifesto", "Caravelle_Manifesto", SecondRound),
                Wikipedia("Caravelle Hotel", "Caravelle_Hotel", SecondRound)),
            Story("7d5d41e6-0bcc-5406-88d2-47179ee93793", poi, 4,
                "Khách sạn đi đóng phim",
                "Năm 2002, khách sạn này đóng vai một khách sạn khác. Đạo diễn Phillip Noyce quay phim Người Mỹ trầm lặng, có nhiều cảnh ở Continental, ngay bên kia quảng trường. Nhưng Continental đang sửa chữa và chi phí quay quá cao, nên Caravelle được hóa trang để đóng thế, dù hai nơi chẳng giống nhau chút nào. Diễn viên Michael Caine ở luôn tại đây. Nhân viên nhớ ông rất dễ mến, hay ngồi uống trà và trò chuyện. Khi phát hiện bữa buffet có món thịt bò nướng kiểu Anh, ông trở thành khách quen của nhà hàng.",
                "The hotel that acted in a film",
                "In 2002 this hotel played the part of another. The director Phillip Noyce was filming The Quiet American, which is set at the Continental, just across the square. But the Continental was being renovated and filming there cost too much, so the Caravelle was made up to stand in for it, although the two look nothing alike. The actor Michael Caine stayed here. The staff remember him as very friendly, drinking tea and chatting. When he discovered roast beef and Yorkshire pudding on the buffet, he became a regular at the restaurant.",
                Wikipedia("Caravelle Hotel", "Caravelle_Hotel", SecondRound))
        ];
    }

    private static PoiStory[] MajesticHotel()
    {
        const string poi = "4ef3047a-0b7f-5747-afcb-b45894bc1dc3";
        return
        [
            Story("a757cfa2-1dcd-5cf8-af71-588f8b2f7675", poi, 1,
                "Khách sạn của người đã khuất",
                "Đây là khách sạn Majestic, nằm ở đầu đường Đồng Khởi, nhìn ra sông Sài Gòn. Khách sạn xây năm 1925, lúc đầu có ba tầng và bốn mươi bốn phòng. Nhiều nơi ghi người xây là Hui Bon Hoa, tức chú Hỏa, một trong những người giàu nhất miền Nam. Nhưng có một điều khó hiểu: chú Hỏa mất từ năm 1901, trong chuyến về thăm quê ở Trung Quốc. Vì vậy, có người nói đúng hơn thì gia đình ông mới là người xây. Đến năm 1948, một phần khách sạn về tay Mathieu Franchini, cũng là chủ khách sạn Continental trên cùng con đường.",
                "The hotel of a man who was already dead",
                "This is the Hotel Majestic, at the river end of Dong Khoi Street. It was built in 1925, with three storeys and forty-four rooms. Many accounts say that the builder was Hui Bon Hoa, known as Uncle Hoa, one of the richest men in the south. But something does not fit: he died in 1901, on a visit to his home town in China. So some say it was really his family who built it. In 1948 part of the hotel was bought by Mathieu Franchini, who also owned the Continental, further up the same street.",
                Wikipedia("Hotel Majestic (Saigon)", "Hotel_Majestic_(Saigon)", SecondRound),
                Wikipedia("Hotel Continental Saigon", "Hotel_Continental_Saigon", SecondRound)),
            Story("df707e3f-2fb9-5352-87b9-0f0c15f4aba4", poi, 2,
                "Ngày đám đông kéo đến",
                "Sau Hiệp định Genève năm 1954, một ủy ban quốc tế được lập ra để giám sát việc đình chiến ở Việt Nam. Văn phòng của họ đặt ngay trong khách sạn Majestic. Ngày 20 tháng 7 năm 1955, đúng một năm sau ngày đất nước bị chia đôi, một đoàn người biểu tình kéo đến đây để phản đối ủy ban. Cuộc biểu tình biến thành bạo động, có đốt phá. Văn phòng ủy ban và cả khách sạn bị hư hại nặng. Mặt tiền sang trọng mà bạn thấy hôm nay từng trải qua một ngày như thế.",
                "The day the crowd came",
                "After the Geneva Accords of 1954 an international commission was set up to supervise the ceasefire in Vietnam. Its offices were in the Hotel Majestic. On the twentieth of July 1955, exactly one year after the country was divided, a crowd of protesters marched here to demonstrate against the commission. The protest turned violent, with burning and destruction. The commission's offices and the hotel as a whole were badly damaged. The elegant front you see today has lived through a day like that.",
                Wikipedia("Hotel Majestic (Saigon)", "Hotel_Majestic_(Saigon)", SecondRound)),
            Story("10c18a74-05a3-5baa-b17b-5a0a48e5138b", poi, 3,
                "Bốn ngày trước khi chiến tranh kết thúc",
                "Ngày 26 tháng 4 năm 1975, bốn ngày trước khi chiến tranh kết thúc, khách sạn này trúng đạn pháo và hư hại nặng. Khi ấy nó cao hơn lúc ban đầu: năm 1965, kiến trúc sư Ngô Viết Thụ, người vẽ Dinh Độc Lập, đã thiết kế thêm hai tầng. Tên của khách sạn cũng thay đổi theo thời cuộc. Có lúc nó là Hoàn Mỹ. Sau năm 1975, nó thành Cửu Long, và dùng làm nhà khách của nhà nước. Rồi cái tên Majestic trở lại.",
                "Four days before the end of the war",
                "On the twenty-sixth of April 1975, four days before the war ended, this hotel was hit by artillery and badly damaged. It was taller by then than at the start: in 1965 two more storeys had been added to a design by Ngo Viet Thu, the architect of the Independence Palace. The name of the hotel changed with the times too. For a while it was the Hoan My. After 1975 it became the Cuu Long, after the Mekong River, and served as a government guest house. Later the name Majestic came back.",
                Wikipedia("Hotel Majestic (Saigon)", "Hotel_Majestic_(Saigon)", SecondRound))
        ];
    }

    private static PoiStory[] XaLoiPagoda()
    {
        const string poi = "7655b46e-588f-5bed-bd36-60519a6e4a39";
        return
        [
            Story("908e2b4d-41c8-5178-97d2-0e01e0950e0b", poi, 1,
                "Ngôi chùa có tháp chuông bảy tầng",
                "Đây là chùa Xá Lợi. Xá lợi là phần còn lại của Đức Phật hay các vị cao tăng sau khi hỏa táng, và ngôi chùa được xây để thờ xá lợi Phật. Chùa được xây năm 1956, khánh thành năm 1958, và được coi là ngôi chùa hiện đại đầu tiên của Sài Gòn: chánh điện chỉ thờ một pho tượng Phật Thích Ca lớn, và có giảng đường cho bốn trăm người. Tháp chuông cao ba mươi hai mét, có bảy tầng. Trên tầng cao nhất treo quả chuông nặng hai tấn, đúc theo mẫu chuông chùa Thiên Mụ ở Huế.",
                "The pagoda with a seven-storey bell tower",
                "This is Xa Loi Pagoda. Xa loi are the relics of the Buddha or of great monks, left after cremation, and this pagoda was built to hold a relic of the Buddha. Work began in 1956 and it opened in 1958. It is described as the first modern-style pagoda in Saigon, with one single large statue of the Buddha in the main hall, and a preaching hall for four hundred people. The bell tower is thirty-two metres high and has seven storeys. At the very top hangs a bell weighing two tonnes, modelled on the bell of Thien Mu Pagoda in Hue.",
                Wikipedia("Xá Lợi Pagoda", "X%C3%A1_L%E1%BB%A3i_Pagoda", SecondRound),
                Page("VnExpress International", "A spiritual high: tallest bell tower in Saigon",
                    "https://e.vnexpress.net/news/travel-life/a-spiritual-high-tallest-bell-tower-in-saigon-3764238.html", SecondRound)),
            Story("b0aa877f-b00f-50fd-8fcc-031c9d17a0a5", poi, 2,
                "Tiếng chiêng lúc nửa đêm",
                "Mùa hè năm 1963, ngôi chùa này là một trung tâm của phong trào Phật giáo phản đối chính quyền Ngô Đình Diệm. Sau nửa đêm, rạng sáng ngày 21 tháng 8, lính đặc biệt và cảnh sát phá cổng xông vào. Trong chùa, người ta đánh chiêng báo động, nhưng tiếng chiêng chìm trong tiếng súng và lựu đạn. Tăng ni chống đỡ bằng những tấm khiên gỗ. Hai nhà sư nhảy qua tường sau, sang khu nhà của cơ quan viện trợ Mỹ, và được cho tị nạn. Hơn hai tháng sau, chính quyền ông Diệm sụp đổ.",
                "The gong at midnight",
                "In the summer of 1963 this pagoda was a centre of the Buddhist protests against the government of Ngo Dinh Diem. Shortly after midnight on the twenty-first of August, special forces and police broke through the gates. Inside, a gong was struck to raise the alarm, but it was drowned out by gunfire and grenades. Monks and nuns defended themselves behind wooden shields. Two monks jumped over the back wall into the grounds of the American aid mission, and were given asylum. A little more than two months later Diem's government fell.",
                Wikipedia("Xá Lợi Pagoda", "X%C3%A1_L%E1%BB%A3i_Pagoda", SecondRound),
                Wikipedia("Arrest and assassination of Ngo Dinh Diem", "Arrest_and_assassination_of_Ngo_Dinh_Diem", SecondRound)),
            Story("b73ae3d1-2e1c-564a-8e12-555cccfc3758", poi, 3,
                "Trái tim không cháy",
                "Năm 1963, hòa thượng Thích Quảng Đức tự thiêu ở Sài Gòn để phản đối việc đàn áp Phật giáo. Các nhân chứng kể rằng khi hỏa táng, trái tim ông không cháy, đốt lại lần nữa vẫn còn nguyên. Trái tim được đưa về chùa Xá Lợi để thờ. Trong cuộc đột kích tháng 8, nó bị lấy đi. Về sau, nó được giữ trong ngân hàng. Đến năm 2025, trái tim được rước ra cho Phật tử chiêm bái, và ngày 29 tháng 12 năm ấy, được an vị vĩnh viễn ở Việt Nam Quốc Tự.",
                "The heart that would not burn",
                "In 1963 the monk Thich Quang Duc set himself on fire in Saigon, to protest against the persecution of Buddhists. Witnesses said that when his body was cremated his heart did not burn, and that it stayed whole even when it was burned again. The heart was brought to Xa Loi Pagoda. In the raid that August it was taken away. Later it was kept in a bank. In 2025 it was brought out for Buddhists to venerate, and on the twenty-ninth of December that year it was laid to rest for good at Vietnam Quoc Tu Pagoda.",
                Page("Tuổi Trẻ", "Lễ an vị vĩnh viễn xá lợi trái tim Bồ tát Thích Quảng Đức tại Việt Nam Quốc Tự",
                    "https://tuoitre.vn/le-an-vi-vinh-vien-xa-loi-trai-tim-bo-tat-thich-quang-duc-tai-viet-nam-quoc-tu-2025122908390169.htm", SecondRound),
                Wikipedia("Xá Lợi Pagoda", "X%C3%A1_L%E1%BB%A3i_Pagoda", SecondRound),
                Page("VnExpress International", "A spiritual high: tallest bell tower in Saigon",
                    "https://e.vnexpress.net/news/travel-life/a-spiritual-high-tallest-bell-tower-in-saigon-3764238.html", SecondRound))
        ];
    }

    private static PoiStory[] ChaTamChurch()
    {
        const string poi = "1bc2c333-fecc-5c8c-9b8a-818b2ab5d140";
        return
        [
            Story("11c08d78-0258-5225-8d8d-02e7cdd2ddbf", poi, 1,
                "Nhà thờ mang tên cha Tam",
                "Đây là nhà thờ Cha Tam, trong Chợ Lớn. Tên chính thức là nhà thờ Thánh Phanxicô Xaviê, nhưng ai cũng gọi theo tên vị linh mục lập ra nó, cha Pierre d'Assou, tức cha Tam. Nhà thờ khởi công ngày 3 tháng 12 năm 1900, khánh thành ngày 10 tháng 1 năm 1902. Quanh nhà thờ khi ấy còn có trường mẫu giáo, nhà nội trú và nhà cho thuê. Sau khi cha Tam mất năm 1934, giáo dân thưa dần. Đến năm 1952, các linh mục từ Trung Quốc sang, và cộng đồng ở đây sống lại.",
                "The church named after Father Tam",
                "This is Cha Tam Church, in Cholon. Its official name is the Church of Saint Francis Xavier, but everyone calls it after the priest who founded it, Pierre d'Assou, known as Father Tam. Work began on the third of December 1900, and the church opened on the tenth of January 1902. Around it there were once a kindergarten, a boarding house and houses for rent. After Father Tam died in 1934 the number of parishioners fell. Then, in 1952, priests arrived from China and brought the community back to life.",
                Page("Local Vietnam", "Cha Tam Church in Saigon – A local guide",
                    "https://localvietnam.com/ho-chi-minh-city/cha-tam-church/", SecondRound)),
            Story("e5890871-c007-56b1-af79-2828c21be320", poi, 2,
                "Buổi sáng cuối cùng của ông Diệm",
                "Sáng ngày 2 tháng 11 năm 1963, hai người đàn ông mặc đồ xám đậm bước qua sân nhà thờ này. Đó là Tổng thống Ngô Đình Diệm và em trai, ông Ngô Đình Nhu. Đêm trước, họ trốn khỏi dinh khi đảo chính nổ ra, và tá túc trong nhà một thương nhân người Hoa ở Chợ Lớn. Hôm ấy là lễ cầu hồn của người Công giáo. Hai ông cầu nguyện và rước lễ. Vài phút sau mười giờ, một xe bọc thép và hai xe jeep đến đón. Họ được hứa sẽ an toàn. Nhưng trên đường về, cả hai bị giết ngay trong xe. Lúc đầu, phe đảo chính nói rằng họ tự sát.",
                "President Diem's last morning",
                "On the morning of the second of November 1963 two men in dark grey suits walked through the yard of this church. They were President Ngo Dinh Diem and his brother Ngo Dinh Nhu. The night before, they had escaped from the palace as a coup broke out, and had taken shelter in the house of a Chinese merchant in Cholon. It was All Souls' Day, when Catholics remember the dead. The brothers prayed and received Communion. Just after ten o'clock an armoured car and two jeeps came for them. They had been promised safety. But on the way back both were killed inside the vehicle. At first the leaders of the coup claimed that they had committed suicide.",
                Wikipedia("Arrest and assassination of Ngo Dinh Diem", "Arrest_and_assassination_of_Ngo_Dinh_Diem", SecondRound),
                Page("Local Vietnam", "Cha Tam Church in Saigon – A local guide",
                    "https://localvietnam.com/ho-chi-minh-city/cha-tam-church/", SecondRound)),
            Story("b988b0be-cb8e-5ea4-9109-49b677412d59", poi, 3,
                "Búp sen trên mái nhà thờ",
                "Nhìn từ xa, đây là một nhà thờ kiểu Gothic, có ngọn tháp cao và những đường nét cân xứng. Nhưng hãy lại gần. Trên mái có những búp sen. Trong các họa tiết có âm dương, ngũ hành và cả hình trong Kinh Dịch. Đó là cách một nhà thờ Công giáo hòa vào khu người Hoa. Bên trong, tường sơn màu xanh bạc hà và trắng, và nước thánh được đựng trong những vỏ sò lớn. Trên tháp có tượng cha Tam, người lập ra nhà thờ, vẫn nhìn xuống Chợ Lớn.",
                "Lotus buds on a church roof",
                "From far away this is a Gothic church, with a tall tower and balanced lines. But come closer. On the roof there are lotus buds. Among the decorations are yin and yang, the five elements, and signs from the Book of Changes. It is how a Catholic church made itself at home among its Chinese neighbours. Inside, the walls are mint green and white, and the holy water is kept in large clam shells. On the tower is a statue of Father Tam, the founder, still looking down on Cholon.",
                Page("Local Vietnam", "Cha Tam Church in Saigon – A local guide",
                    "https://localvietnam.com/ho-chi-minh-city/cha-tam-church/", SecondRound))
        ];
    }

    private static PoiStory[] MarshalTomb()
    {
        const string poi = "24bf0501-14e7-5092-91f8-4af9648bea4e";
        return
        [
            Story("c6547e2a-c5ac-51a9-9e63-6383852c32eb", poi, 1,
                "Ông nào, Bà nào?",
                "Đây là Lăng Ông Bà Chiểu. Nghe tên, nhiều người tưởng đây là lăng của một ông và một bà tên Chiểu. Thật ra, Bà Chiểu là tên vùng đất này, còn Ông là Tả quân Lê Văn Duyệt. Ông sinh trong một gia đình nông dân, theo Nguyễn Ánh đánh Tây Sơn, rồi làm tổng trấn cai quản cả miền Nam. Ông mất năm 1832, và được chôn ở đây cùng vợ. Nhà nghiên cứu Choi Byung Wook nhận xét rằng người Việt hay người Hoa, theo Phật hay theo Chúa, cư dân Sài Gòn đều kính ông.",
                "Which lord, which lady?",
                "This is Lang Ong Ba Chieu. From the name many people think it is the tomb of a lord and a lady called Chieu. In fact Ba Chieu is simply the name of this area, and Ong, the Lord, is Marshal Le Van Duyet. He was born into a peasant family, fought beside Nguyen Anh against the Tay Son, and became viceroy of the whole south. He died in 1832 and is buried here with his wife. The researcher Choi Byung Wook wrote that Vietnamese or Chinese, Buddhist or Christian, the people of Saigon have long honoured him.",
                Wikipedia("Tomb of Lê Văn Duyệt", "Tomb_of_L%C3%AA_V%C4%83n_Duy%E1%BB%87t", SecondRound)),
            Story("8fd74ee1-f776-51bb-b22c-25c0a158b587", poi, 2,
                "Ngôi mộ bị kết tội",
                "Khi còn sống, ông Lê Văn Duyệt dám làm trái ý vua Minh Mạng: ông phản đối việc vua lên ngôi, và che chở những người theo đạo Công giáo. Khi ông mất, nhà vua cho điều tra ông. Con nuôi của ông là Lê Văn Khôi nổi dậy. Dẹp xong, vua cho phá mộ, và dựng lên đó một tấm bia ghi rằng đây là chỗ tên lại cái lộng quyền Lê Văn Duyệt chịu phép nước. Người đã chết vẫn bị xử tội. Phải đến đời vua sau, Thiệu Trị, ông mới được phục hồi danh dự, và ngôi mộ mới được sửa lại.",
                "The tomb that was put on trial",
                "In his lifetime Le Van Duyet dared to go against Emperor Minh Mang: he had opposed his succession, and he protected Christians. After he died the emperor had him investigated. His adopted son, Le Van Khoi, rose in revolt. When the revolt had been put down, the emperor had the tomb destroyed and placed a stone on the ruins. It said that here the eunuch Le Van Duyet, who abused his power, was subjugated by law. A dead man had been punished. Only under the next emperor, Thieu Tri, was his honour restored and his tomb repaired.",
                Wikipedia("Tomb of Lê Văn Duyệt", "Tomb_of_L%C3%AA_V%C4%83n_Duy%E1%BB%87t", SecondRound)),
            Story("445629cc-4a9a-5a5b-95e2-f1aaba2153de", poi, 3,
                "Con hổ sợ giọng nói của ông",
                "Người xưa kể nhiều chuyện về vị tổng trấn này. Học giả Trương Vĩnh Ký chép rằng ông lập một thao trường để người, hổ và voi đấu với nhau. Người ta kể những con hổ ông nuôi đều sợ ông và nghe theo giọng nói của ông. Có lần, một con voi tên Vinh nổi điên. Ông bước đến trước mặt nó, gọi tên và ra lệnh, và nó lập tức dịu xuống. Ông còn mê chọi gà và mê hát tuồng. Đây là những chuyện được kể lại, khó mà kiểm chứng. Nhưng hát tuồng ở đây là chuyện có thật: trong lễ giỗ lần thứ 188 của ông, các nghệ sĩ hát bội đã đến diễn ngay tại lăng.",
                "The tigers that feared his voice",
                "People used to tell many stories about this viceroy. The scholar Truong Vinh Ky recorded that he set up an arena where men, tigers and elephants fought. It was said that the tigers he kept were afraid of him and obeyed his voice. Once an elephant named Vinh went wild. He walked up to it, called its name and gave an order, and it calmed down at once. He also loved cockfights and classical opera. These are tales that were handed down, and hard to check. But the opera is real: on the 188th anniversary of his death, artists came to perform it right here at the tomb.",
                Page("Luật sư Việt Nam", "Oai uy và thú tiêu khiển của Tổng trấn Lê Văn Duyệt",
                    "https://lsvn.vn/oai-uy-va-thu-tieu-khien-cua-tong-tran-le-van-duyet-a22308.html", SecondRound),
                Page("VnExpress", "Hát bội ở Lăng Ông - Bà Chiểu",
                    "https://vnexpress.net/hat-boi-o-lang-ong-ba-chieu-4163769.html", SecondRound))
        ];
    }
}
