using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.Data.Seed;

public static class PoiContentSeedData
{
    private static readonly DateTimeOffset CreatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z");

    public static readonly PoiAudio[] All =
    [
        Script("0f7fb649-d0ba-4bb7-9c05-d5db40cbdf01", "9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01", "vi",
            "Bạn đang ở gần Chợ Bến Thành, một trong những biểu tượng của Thành phố Hồ Chí Minh. Ngôi chợ hiện nay được khánh thành năm 1914, với tháp đồng hồ ở cửa Nam quen thuộc với nhiều thế hệ người Sài Gòn. Bên trong có hàng trăm gian hàng bán vải, đồ lưu niệm, trái cây và các món ăn địa phương."),
        Script("4ebc7203-0ca9-4312-b8f8-6f49169417e1", "9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01", "en",
            "You are near Ben Thanh Market, one of the best-known symbols of Ho Chi Minh City. The present building opened in 1914, and the clock tower above its south gate is a familiar landmark. Inside, hundreds of stalls sell fabric, souvenirs, fruit and local food."),
        Script("5b5b6512-88af-4d0b-9f7b-85f3587b3d9e", "458a1a0e-b524-4e95-92f4-684e80ea7b97", "vi",
            "Trước mặt bạn là Nhà thờ Đức Bà Sài Gòn, được xây dựng từ năm 1877 đến năm 1880. Gạch đỏ ở mặt ngoài được đưa từ Pháp sang. Hai tháp chuông được xây thêm vào năm 1895, tạo nên dáng vẻ của nhà thờ như ngày nay."),
        Script("dba2860f-bfcb-50be-9426-eef33891136a", "458a1a0e-b524-4e95-92f4-684e80ea7b97", "en",
            "In front of you is the Notre-Dame Cathedral of Saigon, built between 1877 and 1880. The red bricks of its facade were brought from France. The two bell towers were added in 1895, giving the cathedral the shape you see today."),
        Script("9173b7b9-9537-536f-bb4d-8dcc0866e0d0", "5807657e-240d-42cb-b6e8-b46fd35652ce", "vi",
            "Bạn đang ở Công viên Tao Đàn, một trong những khoảng xanh lớn ở trung tâm thành phố. Buổi sáng, nhiều người dân đến đây đi bộ, tập thể dục và uống cà phê dưới những hàng cây cổ thụ."),
        Script("596644d9-1e63-54d8-aebd-2a1dbdd4d4b7", "5807657e-240d-42cb-b6e8-b46fd35652ce", "en",
            "You are at Tao Dan Park, one of the largest green spaces in the city centre. In the morning, many locals come here to walk, exercise and drink coffee under the tall old trees."),
        Script("b5c13228-5b1b-5ae6-a6cf-5a4210c0c305", "a76542f8-e34f-45ee-96c9-0e3961c4ca30", "vi",
            "Đây là Bảo tàng Thành phố Hồ Chí Minh. Tòa nhà được xây vào cuối thế kỷ mười chín và từng được gọi là Dinh Gia Long. Ngày nay, bảo tàng giới thiệu lịch sử, văn hóa và quá trình phát triển của thành phố."),
        Script("c19048a2-9e51-528f-8521-e270d891cda1", "a76542f8-e34f-45ee-96c9-0e3961c4ca30", "en",
            "This is the Ho Chi Minh City Museum. The building dates from the late nineteenth century and was once known as Gia Long Palace. Today the museum presents the history, culture and growth of the city."),
        Script("04fb45c2-dc26-476c-bcb9-b9695f0271da", "347dca58-717a-44cc-a470-0d12d2f039d1", "vi",
            "Bạn đang ở gần quán Ốc Vĩnh Khánh 198. Quán mở cửa buổi tối, phục vụ các món ốc nướng, hấp và xào. Đây là điểm dừng chân đầu tiên của tuyến ẩm thực, với hải sản bình dân và không khí nhộn nhịp về đêm."),
        Script("d88b8c85-0005-5a80-8578-c39efe5e06fd", "347dca58-717a-44cc-a470-0d12d2f039d1", "en",
            "You are near Oc Vinh Khanh 198, an evening restaurant serving grilled, steamed and stir-fried snails. It is the first stop of the food walk, known for affordable seafood and a lively night-time atmosphere."),
        Script("a2bf9d8c-75cb-54a6-a951-5dba67aaaea1", "15fc7351-ee99-461d-8c56-8f7e181b5ee1", "vi",
            "Gần bạn là quán Bò Lá Lốt Cô Lan. Thịt bò được cuốn trong lá lốt rồi nướng trên than hồng, ăn kèm bánh tráng, rau sống và mắm nêm. Quán thích hợp cho nhóm bạn đi ăn tối."),
        Script("33902141-f3f8-5eb8-9b97-81cdf2e0e34e", "15fc7351-ee99-461d-8c56-8f7e181b5ee1", "en",
            "Nearby is Bo La Lot Co Lan. Minced beef is wrapped in betel leaves and grilled over charcoal, then eaten with rice paper, fresh herbs and fermented fish sauce. It is a good choice for dinner with friends."),
        Script("6e11295d-94e7-516a-a5c2-d446bfb4937b", "f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13", "vi",
            "Bạn đang ở gần Trà Chanh Sinh Viên 99, quán nước và đồ ăn vặt được các bạn trẻ yêu thích. Một ly trà chanh mát lạnh là lựa chọn hợp lý để nghỉ chân trước khi đi tiếp."),
        Script("c9d395df-f76d-59ef-b2a8-1d5faebc6cd8", "f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13", "en",
            "You are near Tra Chanh Sinh Vien 99, a drinks and snacks shop popular with young people. A cold lemon tea is a good way to rest before you walk on."),
        Script("8a88b73b-908f-516b-ab60-fe80223f1e15", "ba80c3f5-fbbf-4586-b70c-55f70b2787de", "vi",
            "Gần bạn là xe đồ nướng Nướng Dạ Tối 24h. Bạn có thể thử thịt xiên, bạch tuộc và rau củ nướng, chấm cùng muối ớt xanh."),
        Script("83db5f26-e51a-5dc7-b289-e177badb9785", "ba80c3f5-fbbf-4586-b70c-55f70b2787de", "en",
            "Close to you is Nuong Da Toi 24h, a night-time grill cart. Try the meat skewers, octopus and grilled vegetables with green chilli salt."),
        Script("9afaf766-4152-552c-86cc-1abb6ed67bd3", "a4134f4e-0e41-447d-b791-403743213e0d", "vi",
            "Bạn đang ở gần quán Cháo Sườn Đêm Phú Định. Cháo được nấu mịn, ăn cùng sườn non và quẩy giòn. Quán mở từ sớm và bán đến khuya, quen thuộc với người dân trong khu vực."),
        Script("d645a2ca-cb62-5c9c-b4c1-af250b6b1586", "a4134f4e-0e41-447d-b791-403743213e0d", "en",
            "You are near Chao Suon Dem Phu Dinh. The rice porridge is smooth and served with tender pork ribs and crispy dough sticks. It opens early, closes late, and is well known to people in the area."),
        Script("26946e03-63ac-5ae2-b62c-d17d6d0c6ddc", "daeb6942-24d9-4d7e-89ec-b4836afefdae", "vi",
            "Gần bạn là xe Bánh Tráng Nướng KTX. Bánh tráng được nướng giòn trên bếp than với trứng, hành lá và tôm khô, theo phong cách Đà Lạt."),
        Script("9934b416-bd00-5240-91c7-a81ec925462c", "daeb6942-24d9-4d7e-89ec-b4836afefdae", "en",
            "Nearby is Banh Trang Nuong KTX, a cart selling grilled rice paper in the style of Da Lat, topped with egg, spring onion and dried shrimp."),
        Script("cbb640de-0ae4-5a30-8484-6cc0f6ca320d", "c2bfa8d1-331d-4a6d-809f-01c1b248699c", "vi",
            "Bạn đang ở gần quán Bún Thái Hải Sản Cô Mây. Tô bún có nước dùng chua cay, ăn cùng tôm, mực và rau tươi. Nếu không quen ăn cay, bạn nhớ dặn quán giảm ớt nhé."),
        Script("4375e917-21b4-5094-9c40-19f41989572a", "c2bfa8d1-331d-4a6d-809f-01c1b248699c", "en",
            "You are near Bun Thai Hai San Co May. Its noodle soup has a hot and sour broth with shrimp, squid and fresh vegetables. If you do not eat spicy food, ask for less chilli."),
        Script("5b003e53-609b-5391-85ea-09e5c1357893", "31ab5dfa-4db0-4f37-b280-d82d01f5c34c", "vi",
            "Gần bạn là quầy Kem Cuộn Đêm Sài Gòn. Kem được cán mỏng trên mặt đá lạnh rồi cuộn lại ngay trước mắt bạn, rất hợp để kết thúc buổi tối."),
        Script("eecec807-e0bd-55bc-8dde-30420cba6080", "31ab5dfa-4db0-4f37-b280-d82d01f5c34c", "en",
            "Nearby is Kem Cuon Dem Sai Gon. The ice cream is spread thin on a frozen plate and rolled up in front of you, a sweet way to end the evening."),
        Script("0dd0dbd8-6e37-589d-8de8-ff44b21b5c78", "99d5b24a-8ef9-48cf-ad63-c4b5107f8b25", "vi",
            "Bạn đang ở gần hàng Phá Lấu Hẻm 99. Phá lấu là món lòng được hầm với nước dừa và gia vị, thường ăn cùng bánh mì hoặc mì gói. Đây là món ăn đường phố quen thuộc của người Sài Gòn."),
        Script("2973c7e0-b4c0-5afd-bd43-03b557731fd1", "99d5b24a-8ef9-48cf-ad63-c4b5107f8b25", "en",
            "You are near Pha Lau Hem 99. Pha lau is offal stewed in coconut water and spices, usually eaten with bread or instant noodles. It is a classic Saigon street dish."),
        Script("dbdb5535-cb17-537d-9d03-defd02768310", "6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8", "vi",
            "Gần bạn là quán Mì Trộn Phố Đêm, bán mì trộn và hoành thánh. Sợi mì dai được trộn với nước sốt đậm đà, ăn kèm thịt băm và rau xanh."),
        Script("2fbabf3d-f712-539d-85cd-ffdc1d48ee35", "6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8", "en",
            "Nearby is Mi Tron Pho Dem, serving mixed noodles and wontons. The chewy noodles are tossed in a rich sauce with minced pork and greens.")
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
}
