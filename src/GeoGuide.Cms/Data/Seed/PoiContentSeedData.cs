using GeoGuide.Cms.Models;
using GeoGuide.Shared;

namespace GeoGuide.Cms.Data.Seed;

public static class PoiContentSeedData
{
    private static readonly DateTimeOffset CreatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z");

    public static readonly PoiAudio[] All =
    [
        Script("0f7fb649-d0ba-4bb7-9c05-d5db40cbdf01", "9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01", "vi",
            "Đây là Chợ Bến Thành, một trong những biểu tượng của Thành phố Hồ Chí Minh. Ngôi chợ hiện nay được khánh thành năm 1914, với tháp đồng hồ ở cửa Nam quen thuộc với nhiều thế hệ người Sài Gòn. Bên trong có hàng trăm gian hàng bán vải, đồ lưu niệm, trái cây và các món ăn địa phương."),
        Script("4ebc7203-0ca9-4312-b8f8-6f49169417e1", "9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01", "en",
            "This is Ben Thanh Market, one of the best-known symbols of Ho Chi Minh City. The present building opened in 1914, and the clock tower above its south gate is a familiar landmark. Inside, hundreds of stalls sell fabric, souvenirs, fruit and local food."),
        Script("5b5b6512-88af-4d0b-9f7b-85f3587b3d9e", "458a1a0e-b524-4e95-92f4-684e80ea7b97", "vi",
            "Đây là Nhà thờ Đức Bà Sài Gòn, được xây dựng từ năm 1877 đến năm 1880. Gạch đỏ ở mặt ngoài được đưa từ Pháp sang. Hai tháp chuông được xây thêm vào năm 1895, tạo nên dáng vẻ của nhà thờ như ngày nay."),
        Script("dba2860f-bfcb-50be-9426-eef33891136a", "458a1a0e-b524-4e95-92f4-684e80ea7b97", "en",
            "This is the Notre-Dame Cathedral of Saigon, built between 1877 and 1880. The red bricks of its facade were brought from France. The two bell towers were added in 1895, giving the cathedral the shape you see today."),
        Script("9173b7b9-9537-536f-bb4d-8dcc0866e0d0", "5807657e-240d-42cb-b6e8-b46fd35652ce", "vi",
            "Đây là Công viên Tao Đàn, một trong những công viên lớn nhất thành phố, rộng khoảng mười héc ta. Khu này vốn là vườn của dinh Toàn quyền Pháp, sau được tách ra thành công viên. Người Sài Gòn xưa gọi đây là vườn Ông Thượng. Mỗi năm, trước Tết, hội hoa xuân được tổ chức tại đây."),
        Script("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7", "5807657e-240d-42cb-b6e8-b46fd35652ce", "en",
            "This is Tao Dan Park, one of the largest parks in the city, covering about ten hectares. It used to be the garden of the French Governor's palace, and later became a park of its own. People in old Saigon called it Ong Thuong Garden. A spring flower festival is held here every year before Tet."),
        Script("b5c13228-5b1b-5ae6-a6cf-5a4210c0c305", "a76542f8-e34f-45ee-96c9-0e3961c4ca30", "vi",
            "Đây là Bảo tàng Thành phố Hồ Chí Minh. Tòa nhà được xây vào cuối thế kỷ mười chín và từng được gọi là Dinh Gia Long. Ngày nay, bảo tàng giới thiệu lịch sử, văn hóa và quá trình phát triển của thành phố."),
        Script("c19048a2-9e51-528f-8521-e270d891cda1", "a76542f8-e34f-45ee-96c9-0e3961c4ca30", "en",
            "This is the Ho Chi Minh City Museum. The building dates from the late nineteenth century and was once known as Gia Long Palace. Today the museum presents the history, culture and growth of the city."),
        Script("0516cb1c-dceb-5559-8a0c-41ca31bf858a", "91f6b815-2206-532a-8ccf-09a5bbc21843", "vi",
            "Đây là đầu phố ẩm thực Vĩnh Khánh, phía đường Bến Vân Đồn. Con phố chạy đến đường Tôn Đản và trở thành phố ẩm thực từ tối 30 tháng 3 năm 2018. Nơi đây nổi tiếng nhất với các quán ốc. Năm 2025, tạp chí Time Out xếp Vĩnh Khánh thứ mười trong danh sách những con đường hấp dẫn nhất thế giới. Phố sôi động từ chiều đến khuya."),
        Script("89e2df85-41df-549b-8b9f-c97a8f3d9d12", "91f6b815-2206-532a-8ccf-09a5bbc21843", "en",
            "This is the start of Vinh Khanh Food Street, on the Ben Van Don side. The street runs to Ton Dan Street and became a food street on the evening of the thirtieth of March 2018. It is best known for its snail restaurants. In 2025, Time Out magazine ranked it tenth among the coolest streets in the world. It is lively from the afternoon until late at night."),
        Script("e2e0d4be-991d-54f9-8964-239dc3c18408", "dacaea97-3acd-599f-8913-193a2acf6f30", "vi",
            "Gần bạn là quán Ốc Phát, ở số 361 Vĩnh Khánh. Quán bán nhiều loại ốc như ốc móng tay, ốc hương và ốc mỡ. Ngoài hải sản, bạn có thể gọi cơm chiên cá mặn, chân gà hoặc lẩu Thái để ăn cùng nhóm bạn."),
        Script("f4a952f7-42d4-5e71-ad88-1e1794311eca", "dacaea97-3acd-599f-8913-193a2acf6f30", "en",
            "Close to you is Oc Phat, at 361 Vinh Khanh Street. It serves many kinds of snails and shellfish, such as razor clams and sweet snails. Besides seafood, you can order salted fish fried rice, chicken feet or a Thai hot pot to share."),
        Script("6c9bfd83-c01e-5181-8b6d-f5555073f758", "0cea2ae7-5258-579d-9000-04d0e5ac4468", "vi",
            "Gần bạn là quán Ốc Thảo, ở số 383 Vĩnh Khánh. Quán khởi đầu từ một xe ốc nhỏ, nay là một trong những quán ốc quen thuộc của phố. Bạn có thể thử hàu xào bơ tỏi, ốc gai nướng muối ớt hoặc ốc tỏi nướng mỡ hành."),
        Script("2c2d6b0e-23cb-53c0-bfcf-7e13aa9b38ee", "0cea2ae7-5258-579d-9000-04d0e5ac4468", "en",
            "Close to you is Oc Thao, at 383 Vinh Khanh Street. It began as a small snail cart and is now one of the familiar snail restaurants on the street. Try the oysters fried with garlic butter, or the snails grilled with chilli salt or spring onion oil."),
        Script("826e21d1-7812-54d1-a5c0-dd33d1bb41a5", "0d0c5121-1a7a-57cd-8e72-03dcb0350d64", "vi",
            "Đây là quán Ốc Vũ, số 37 Vĩnh Khánh. Quán bán ốc và hải sản. Những món được giới thiệu là sò điệp nướng trứng, ốc nhảy hấp sả và ốc tỏi nướng muối ớt."),
        Script("73bee01c-ea97-5b88-b4d8-678e95a8e48f", "0d0c5121-1a7a-57cd-8e72-03dcb0350d64", "en",
            "This is Oc Vu, at 37 Vinh Khanh Street. It serves snails and seafood. Recommended dishes are scallops grilled with egg, jumping snails steamed with lemongrass, and snails grilled with chilli salt."),
        Script("23fc3a3b-8670-5405-b913-dd0bbee54a30", "79a73bbb-3938-56cf-b796-d9be2a121cc4", "vi",
            "Đây là Ốc Oanh, số 534 Vĩnh Khánh. Quán có tên trong cẩm nang Michelin 2026 với các món hải sản nấu theo rất nhiều cách. Bàn đặt ngoài trời, không có máy lạnh. Món được giới thiệu là càng ghẹ rang muối ớt, bạch tuộc nướng và chân gà nướng. Theo cẩm nang Michelin, quán mở từ một giờ chiều đến ba giờ sáng."),
        Script("606e6b10-ea57-5f32-920c-308cafe29bef", "79a73bbb-3938-56cf-b796-d9be2a121cc4", "en",
            "This is Oc Oanh, at 534 Vinh Khanh Street. It is listed in the 2026 Michelin Guide for seafood cooked in countless ways. The tables are in the open air, without air conditioning. Recommended dishes are crab claws with chilli salt, grilled octopus and grilled chicken feet. According to the Michelin Guide, it is open from one in the afternoon until three in the morning."),
        Script("928eddcb-97d7-5188-9fb4-99e2f6a72c50", "7cd3c30a-7e36-53a2-a3e3-12cc042264e3", "vi",
            "Gần bạn là Lãng Quán, ở số 531 Vĩnh Khánh. Đây là quán nhậu bình dân mở đến khuya, bán các món nướng, lẩu, bò, heo và hải sản. Quán hợp để ngồi lâu cùng nhóm bạn."),
        Script("500ae527-0a19-5772-8602-43da9696135c", "7cd3c30a-7e36-53a2-a3e3-12cc042264e3", "en",
            "Close to you is Lang Quan, at 531 Vinh Khanh Street. It is a casual late-night restaurant with grilled dishes, hot pots, beef, pork and seafood. It is a good place to sit for a while with friends."),
        Script("70252850-740d-5b59-9dc4-f8af43fc1fc0", "c1f7f987-719a-5000-8cd0-2b2f991378ff", "vi",
            "Đây là quán Bún thịt nướng Cô Nga, số 14 Vĩnh Khánh. Quán bán bún với thịt nướng, chả giò và đồ chua, mở đến khuya. Nếu muốn ăn mỗi thứ một ít, nhiều khách gọi tô đặc biệt."),
        Script("29809e23-b23e-5f8a-96eb-d5c22d7a0535", "c1f7f987-719a-5000-8cd0-2b2f991378ff", "en",
            "This is Bun Thit Nuong Co Nga, at 14 Vinh Khanh Street. It serves rice noodles with grilled pork, fried spring rolls and pickles until late at night. To try a bit of everything, many guests order the special bowl."),

        // Source: en.wikipedia.org/wiki/Saigon_Central_Post_Office.
        Script("525dd446-cff7-505b-b739-53e8fed2546b", "97076944-e23c-593b-9465-879238695de6", "vi",
            "Đây là Bưu điện Trung tâm Sài Gòn, được xây từ năm 1886 đến năm 1891 theo thiết kế của kiến trúc sư Alfred Foulhoux. Trên tường ngoài có những tấm biển ghi tên các nhà khoa học như Morse, Volta, Ohm và Faraday. Bước vào trong, bạn sẽ thấy hai tấm bản đồ lớn vẽ năm 1892: một tấm là các đường dây điện báo ở miền Nam Việt Nam và Campuchia, tấm kia là Sài Gòn và vùng phụ cận."),
        Script("fb36f7fc-0a80-5f73-b4b2-09538af7de83", "97076944-e23c-593b-9465-879238695de6", "en",
            "This is the Saigon Central Post Office, built between 1886 and 1891 to a design by the architect Alfred Foulhoux. Plaques on the outside wall name scientists such as Morse, Volta, Ohm and Faraday. Step inside to see two large maps painted in 1892: one shows the telegraph lines of southern Vietnam and Cambodia, the other shows Saigon and its surroundings."),

        // Sources: vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html, vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html.
        Script("f4d81550-d2b6-51e8-8396-1252811e74ec", "68609aa7-15af-5aa8-9403-bb95b1778b4b", "vi",
            "Đây là Dinh Độc Lập, do kiến trúc sư Ngô Viết Thụ thiết kế. Công trình khởi công ngày 1 tháng 7 năm 1962 và khánh thành ngày 31 tháng 10 năm 1966, trên nền dinh Norodom cũ của người Pháp. Nhìn từ trên cao, dinh có hình chữ Cát, nghĩa là may mắn. Bức rèm đá quanh tầng hai mô phỏng những đốt trúc. Trưa ngày 30 tháng 4 năm 1975, xe tăng húc đổ cổng dinh, đánh dấu chiến tranh kết thúc."),
        Script("5ed46aa0-8b7c-5c1f-abfe-71141d5f07c8", "68609aa7-15af-5aa8-9403-bb95b1778b4b", "en",
            "This is the Independence Palace, designed by the architect Ngo Viet Thu. Work began on the first of July 1962, and the palace opened on the thirty-first of October 1966, on the site of the French-built Norodom Palace. Seen from above, it has the shape of a Chinese character that means good fortune. The stone screen around the second floor imitates joints of bamboo. At noon on the thirtieth of April 1975, tanks broke through the gates, marking the end of the war."),

        // Sources: historicvietnam.com/the-municipal-theatre, en.wikipedia.org/wiki/Ho_Chi_Minh_City_Opera_House.
        Script("06316341-f9b1-5b9c-968f-f3ce3e11a320", "98746c51-5519-5c15-9218-640a6dd9d6d3", "vi",
            "Đây là Nhà hát Thành phố, khánh thành tháng 1 năm 1900. Từ giữa những năm 1950, nơi đây không còn biểu diễn mà trở thành trụ sở Quốc hội, rồi Hạ nghị viện của Việt Nam Cộng hòa. Sau khi đất nước thống nhất, tòa nhà trở lại làm nhà hát. Mặt tiền từng bị bỏ bớt hoa văn vì bị chê là rườm rà, rồi được phục hồi một phần vào năm 1998, dịp Sài Gòn tròn 300 năm."),
        Script("07750a6b-69f6-56c3-8b5b-7b0c1aa53ca0", "98746c51-5519-5c15-9218-640a6dd9d6d3", "en",
            "This is the Municipal Theatre, also called the Saigon Opera House, which opened in January 1900. From the mid 1950s there were no shows here: the building housed the National Assembly, and later the Lower House, of the Republic of Vietnam. After reunification it became a theatre again. Some of the decoration on its front was once removed because people found it too ornate. Part of it was restored in 1998, when Saigon turned 300."),

        // Places with stories only: the QR page reads the first story.
        .. FirstStory("6e885a0f-7f5e-5873-9063-32bb355f783b", "997e3b33-e282-5e98-8f7e-f004e6ad4bcf", "72871584-a1a0-5fb0-8edd-3f19d85e0e70"),
        .. FirstStory("94e395f5-92b3-5a2e-85c2-cd1fc7140366", "3c797dea-1999-53ef-a485-78964b9c853b", "4c18cf5b-549d-5ea6-a59d-9f6ff4c0ce1f"),
        .. FirstStory("3933356b-12be-5f20-81bc-773dd38408f1", "112ec228-7834-59bf-9d5b-ffa6466511f5", "48869429-3237-57e8-aeb5-7ada439b68fc"),
        .. FirstStory("5fd2bfe0-7ebb-584a-a93f-51f99711cfef", "d27cedc0-3cdd-50fb-8133-f791d130e5df", "52c4ee3e-45c1-549f-9b3a-208ca9949790"),
        .. FirstStory("269136a0-1a33-5c6d-97ba-d62f633d8e63", "7cada9a6-6301-5f0b-9eb1-b14f16618069", "935ea9aa-995d-5e6a-8c6c-968a275c794c"),
        .. FirstStory("b14350c2-9d7a-59a0-badd-a8551735b4cc", "07661432-5fc8-5e94-b9dd-8be98122eef6", "901aeacf-6a9d-5ccd-b791-5949cd0576ac"),
        .. FirstStory("bf3b357d-ae29-583a-a46e-225bb863b27d", "b0e3d03a-81bc-56b1-9b0a-65ff6f43d7a3", "cbce3fd2-08aa-52ca-a9e3-06148e65c9ba"),
        .. FirstStory("df4602d3-e78b-5782-9989-7790e997320b", "46b30ce6-5b93-5144-a943-cb7adbc59001", "764a310c-1c97-542c-a8cc-175ffac053a4"),
        .. FirstStory("64a399fa-f9e3-595e-93df-4779068cba44", "4c4f3066-197f-527b-b238-944072a4618b", "d7d63a01-1b63-5f43-bcb2-5a0ba17465f8"),
        .. FirstStory("b263eb11-a1ac-5457-bb87-4c30597cd507", "a987380b-7f3d-5084-87e7-2403503eb7cc", "b14cb75f-c039-59ff-862d-ee8a61eceb27"),
        .. FirstStory("edc288ca-a186-5d0e-8d75-7bbe01bbe825", "f184578c-94d6-5ac8-b89a-ec230b055ea2", "f1b88c09-7c68-5837-a7ab-f543dc2bc820"),
        .. FirstStory("a406bbbb-c440-5f35-a6d9-af518425321e", "e446ecdf-70ac-564a-b429-2d2a004d5bfd", "cb3dc27e-1152-510f-8ffa-8ead33727047"),
        .. FirstStory("8c48941c-5dd9-55ab-a896-62de678c4967", "c435dd0f-82aa-529f-bfd6-f7b2157d8b06", "1957a90e-4559-5e92-ac68-db445f956856"),
        .. FirstStory("22d6e1db-38c1-5f3e-9541-1cdf679c0556", "3b42087d-1b46-5ed0-9032-bcfbacd76e15", "dc513b08-c251-5f92-9922-44ecd223e534"),
        .. FirstStory("2d1b290b-5f20-5847-a970-45b071046a5d", "9808b82c-0325-59ff-88fd-fd9e9d10093c", "75f7be89-fde3-588f-bdd1-433379443d6f"),
        .. FirstStory("3a8003f7-ba71-5fdb-87f8-72583d1a0080", "d780f0d1-b853-5473-a824-18abffd1c916", "6f523215-7760-5cd0-9528-549823ea2679"),
        .. FirstStory("e85cdd6b-d177-5ad7-9702-0cb2ad31633b", "be2614b6-dbad-5a71-bbff-abb704870a06", "ee6ede02-4864-5ad4-85df-0a6dc9d6a63f"),
        .. FirstStory("c854d2ce-2a97-5ffb-a97b-26c6c3fba913", "4111bb02-5ef2-571f-8a2d-5d238f4cbbe9", "c3987e6b-a3fd-5f50-8e6a-dee6d1510fc1"),
        .. FirstStory("6b73c26e-389f-5854-9058-e237a902bd7a", "f3924c2f-3788-51f2-96f4-204b2c7b463c", "0f8845d6-deb3-528d-b7c4-4919d04c88b0"),
        .. FirstStory("c377114c-d00f-53b6-96ec-6f744326e078", "d4709c7d-c7d3-506f-b744-5960f8964b3f", "e18940d6-f555-51c7-abdf-03a5c6696fb5"),
        .. FirstStory("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3", "947576f4-5d96-5957-af38-8776d1e456e1", "1812cf8d-cff5-52a1-8a21-54ed3c08c0a6"),
        .. FirstStory("4ef3047a-0b7f-5747-afcb-b45894bc1dc3", "68d52e5b-d1fc-5b7a-8e50-c470c1c22828", "af573642-0b0f-5221-b271-6c59ec2425dd"),
        .. FirstStory("7655b46e-588f-5bed-bd36-60519a6e4a39", "13d69748-a7ef-5136-b3b6-6003d2f4fc5b", "f06fd695-b74e-5244-9661-fd31790a05e8"),
        .. FirstStory("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140", "c460f9fa-2e7e-5b71-bdcd-1c003be32d26", "6c264e35-5ce0-59a4-a3ff-b308659c02ce"),
        .. FirstStory("24bf0501-14e7-5092-91f8-4af9648bea4e", "2deab545-7f22-51b4-bc89-9cc8df4ed94e", "192a5632-6e05-55ab-af8a-884821e5f906")
    ];

    private static PoiAudio Script(string id, string poiId, string languageCode, string text) => new()
    {
        Id = Guid.Parse(id),
        PoiId = Guid.Parse(poiId),
        LanguageCode = languageCode,
        ContentType = PoiContentType.TtsScript,
        TtsContent = text,
        CreatedAt = CreatedAt,
        UpdatedAt = CreatedAt
    };

    private static PoiAudio[] FirstStory(string poiId, string vietnameseId, string englishId)
    {
        var story = PoiStorySeedData.All.Single(s => s.PoiId == Guid.Parse(poiId) && s.OrderIndex == 1);
        string Text(string language) => story.Texts.Single(t => t.LanguageCode == language).Script;
        return
        [
            Script(vietnameseId, poiId, Languages.Vietnamese, Text(Languages.Vietnamese)),
            Script(englishId, poiId, Languages.English, Text(Languages.English))
        ];
    }
}
