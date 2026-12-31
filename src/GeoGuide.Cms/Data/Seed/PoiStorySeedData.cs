using GeoGuide.Cms.Models;
using GeoGuide.Shared;
using static GeoGuide.Cms.Data.Seed.SourceSeedData;

namespace GeoGuide.Cms.Data.Seed;

/// <summary>
/// True stories about the places. Rules: write in our own words, name a source for each story, leave out what no source
/// says, and tell the visitor when sources disagree or when something is only a legend.
/// The app starts with the first story of a place, so that one also says where the visitor is.
/// </summary>
public static partial class PoiStorySeedData
{
    public static readonly PoiStory[] All =
    [
        .. Cathedral(), .. PostOffice(), .. IndependencePalace(), .. Theatre(),
        .. BenThanhMarket(), .. CityMuseum(), .. TaoDanPark(), .. CityHall(),
        .. NguyenHueStreet(), .. FineArtsMuseum(), .. HistoryMuseum(), .. DragonHouse(),
        .. MongBridge(), .. TurtleLake(), .. TanDinhChurch(), .. HuyenSyChurch(),
        .. WarRemnants(), .. JadeEmperorPagoda(), .. ThienHauTemple(), .. MeLinhSquare(),
        .. ContinentalHotel(), .. BookStreet(), .. Zoo(), .. MariammanTemple(),
        .. BinhTayMarket(), .. GiaLongBuilding(), .. RexHotel(), .. CaravelleHotel(),
        .. MajesticHotel(), .. XaLoiPagoda(), .. ChaTamChurch(), .. MarshalTomb()
    ];

    private static PoiStory[] Cathedral()
    {
        const string poi = "458a1a0e-b524-4e95-92f4-684e80ea7b97";
        var wikipedia = Wikipedia("Notre-Dame Cathedral Basilica of Saigon", "Notre-Dame_Cathedral_Basilica_of_Saigon");
        var history = Page("hddmvn.net", "Lịch sử Nhà thờ Đức Bà Sài Gòn", "https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/");
        var bells = Page("VietNamNet", "Nhà thờ Đức Bà Sài Gòn chuẩn bị hạ dàn chuông cổ 28,5 tấn", "https://dantocphattrien.vietnamnet.vn/nha-tho-duc-ba-sai-gon-chuan-bi-ha-dan-chuong-co-28-5-tan-81150.html");
        return
        [
            Story("02d083fe-d02b-52e2-a8b3-716633126004", poi, 1,
                "Lớp gạch không cần áo",
                "Đây là Nhà thờ Đức Bà Sài Gòn. Hãy nhìn những bức tường đỏ: người ta xây xong rồi để trần, không tô trát gì cả. Gạch được đưa từ Pháp sang, và gần một thế kỷ rưỡi sau vẫn giữ màu hồng tươi. Gạch từ thành phố nào thì mỗi nơi ghi một khác: có tài liệu viết Marseille, có tài liệu viết Toulouse. Bản thiết kế của ông Bourard được chọn từ mười tám đồ án. Viên đá đầu tiên đặt ngày 7 tháng 10 năm 1877, và nhà thờ khánh thành đúng lễ Phục sinh năm 1880.",
                "Bricks that need no coat",
                "This is the Notre-Dame Cathedral of Saigon. Look at the red walls: they were built and then left bare, with no plaster at all. The bricks came from France, and almost a century and a half later they still keep their bright colour. Which French city they came from depends on whom you ask: one history says Marseille, another says Toulouse. The design, by a man named Bourard, was chosen from eighteen entries. The first stone was laid on the seventh of October 1877, and the church opened on Easter Day 1880.",
                history, wikipedia),
            Story("f11931f8-0d7e-5342-8bb8-8b83a267c2b4", poi, 2,
                "Quả chuông nặng gần chín tấn",
                "Khi mới khánh thành, nhà thờ chưa có hai chóp nhọn mà bạn đang thấy. Chúng được xây thêm vào năm 1895. Bên trong tháp treo sáu quả chuông đúc ở Pháp, mỗi quả mang tên một nốt nhạc. Quả lớn nhất là chuông Sol, nặng 8.785 ký, miệng rộng hơn hai mét. Theo một tài liệu về nhà thờ, chuông Sol chỉ ngân mỗi năm một lần, vào đêm Giáng sinh. Từ năm 2017, nhà thờ được trùng tu. Cuối năm 2026, ban trùng tu cho biết dự kiến năm 2027 sẽ hạ cả dàn chuông xuống đất để làm lại giá treo đã hư hỏng nặng.",
                "The bell that weighs almost nine tonnes",
                "When the church opened, it did not have the two pointed spires you see now. They were added in 1895. Inside the towers hang six bells cast in France, each named after a musical note. The largest, called Sol, weighs 8,785 kilograms and is more than two metres wide at the mouth. According to one history of the church, Sol rings only once a year, on Christmas Eve. The church has been under restoration since 2017. At the end of 2026 the restoration team said it plans to lower all the bells to the ground in 2027, to rebuild the badly damaged frame that holds them.",
                bells, history),
            Story("a752d5e6-2f17-5e81-ab47-4b07ebf5db86", poi, 3,
                "Chiếc bệ đổi tượng",
                "Hãy nhìn bức tượng trước nhà thờ. Chiếc bệ dưới chân tượng có tuổi đời lớn hơn tượng. Năm 1903, người Pháp dựng ở đây tượng đồng giám mục Bá Đa Lộc dắt tay hoàng tử Cảnh. Năm 1945, tượng bị phá, chỉ còn lại chiếc bệ đá trống. Mười bốn năm sau, một bức tượng mới từ Ý sang: Đức Mẹ Hòa Bình, tạc bằng đá cẩm thạch trắng, cao 4,6 mét, nặng 5,8 tấn. Tượng được đặt lên chiếc bệ cũ ngày 16 tháng 2 năm 1959. Cũng từ đó, mọi người quen gọi nơi này là Nhà thờ Đức Bà.",
                "The pedestal that changed statues",
                "Look at the statue in front of the church. The pedestal is older than the statue on top of it. In 1903 the French put up a bronze of Bishop Pigneau de Béhaine here, leading young Prince Canh by the hand. In 1945 it was torn down, and only the empty stone base was left. Fourteen years later a new statue came from Italy: Our Lady of Peace, in white marble, 4.6 metres tall and weighing 5.8 tonnes. She was placed on the old base on the sixteenth of February 1959. Since then people have called this church Notre-Dame.",
                history, wikipedia),
            Story("32618119-1606-5971-838d-9597a5dc78d4", poi, 4,
                "Tin đồn về những giọt nước mắt",
                "Tháng 10 năm 2005, có tin đồn rằng tượng Đức Mẹ trước nhà thờ đang khóc. Người ta nói thấy một vệt nước chảy dọc má phải của tượng. Hàng nghìn người đổ về, đông đến mức chính quyền phải chặn xe quanh nhà thờ. Các vị lãnh đạo Công giáo ở Việt Nam khi đó cho biết họ không xác nhận được chuyện tượng khóc. Đến nay, câu chuyện vẫn dừng ở đó: một tin đồn, và một đám đông có thật.",
                "A rumour of tears",
                "In October 2005 word spread that the statue of Our Lady in front of the church was crying. People said they saw a trace of water running down her right cheek. Thousands came, so many that the authorities stopped the traffic around the church. The leaders of the Catholic Church in Vietnam said they could not confirm the tears. That is where the story still stands: a rumour, and a crowd that was very real.",
                wikipedia)
        ];
    }

    private static PoiStory[] PostOffice()
    {
        const string poi = "97076944-e23c-593b-9465-879238695de6";
        var wikipedia = Wikipedia("Saigon Central Post Office", "Saigon_Central_Post_Office");
        return
        [
            Story("6d5d171d-b4a3-55a2-a7b5-925fc3b5fee2", poi, 1,
                "Không phải của ông Eiffel",
                "Đây là Bưu điện Trung tâm Sài Gòn. Nếu có ai nói tòa nhà này do Gustave Eiffel thiết kế, đừng vội tin. Nhà nghiên cứu Tim Doling đã đi tìm gốc của câu chuyện đó, và lần ra một tập tài liệu hướng dẫn thuyết minh in năm 1990. Còn báo chí thời xây dựng thì ghi một cái tên khác: Alfred Foulhoux, kiến trúc sư trưởng của Nam Kỳ. Báo Le Temps viết như vậy năm 1888, và một tạp chí kiến trúc nhắc lại năm 1891, khi tòa nhà hoàn thành. Vài tháng sau, tháng 1 năm 1892, Foulhoux đột ngột qua đời. Đây là công trình lớn cuối cùng của ông.",
                "Not by Mr Eiffel",
                "This is the Saigon Central Post Office. If someone tells you that Gustave Eiffel designed it, do not believe it too quickly. The historian Tim Doling went looking for the origin of that story and traced it to a guide's handbook from 1990. Newspapers from the time of construction give another name: Alfred Foulhoux, chief architect of Cochinchina. The Paris paper Le Temps said so in 1888, and an architecture journal repeated it in 1891, when the building was finished. A few months later, in January 1892, Foulhoux died suddenly. This was his last major work.",
                Page("Historic Vietnam (Tim Doling)", "Debunking the Eiffel myth", "https://www.historicvietnam.com/debunking-the-eiffel-myth/"), wikipedia),
            Story("6e23ccd8-6d4c-51fa-a850-4beff20cf7ab", poi, 2,
                "Hai tấm bản đồ và một bức tường nhà khoa học",
                "Trước khi vào, hãy tìm những tấm biển trên tường ngoài: Morse, Ampère, Volta, Ohm, Faraday. Đó là tên những người đặt nền cho điện và điện báo, vì thời ấy bưu điện cũng là nơi đánh điện tín. Người Sài Gòn gọi nơi này là Sở Dây thép. Bước qua cửa, bạn sẽ thấy hai tấm bản đồ lớn vẽ năm 1892. Một tấm là các đường dây điện báo ở miền Nam Việt Nam và Campuchia. Tấm kia là Sài Gòn và vùng phụ cận hơn một thế kỷ trước. Thử tìm xem chỗ bạn đang đứng khi đó nằm ở đâu.",
                "Two maps and a wall of scientists",
                "Before you go in, look for the plaques on the outside wall: Morse, Ampère, Volta, Ohm, Faraday. These people laid the groundwork for electricity and the telegraph, because in those days a post office also sent telegrams. People in Saigon called this place the Wire Office. Inside the door hang two large maps from 1892. One shows the telegraph lines of southern Vietnam and Cambodia. The other shows Saigon and its surroundings more than a century ago. Try to find the spot where you are standing.",
                wikipedia),
            Story("a114820e-2765-5975-aa32-1b963985bdec", poi, 3,
                "Người viết thư thuê cuối cùng",
                "Suốt ba thập niên, trong bưu điện này có một ông cụ ngồi viết thư giùm người khác. Ông tên Dương Văn Ngộ, sinh năm 1930 ở Sài Gòn. Ông vào làm chính thức tại đây năm 1948, bắt đầu bằng việc phân loại thư. Đến tuổi nghỉ hưu, năm 1990, ông xin ở lại bàn viết thư thuê. Ông đọc và viết được tiếng Việt, tiếng Pháp và tiếng Anh, nên đã viết hàng nghìn lá thư gửi đi khắp thế giới. Ông nghỉ hẳn năm 2021, khi đã ngoài chín mươi, và mất ngày 1 tháng 8 năm 2023. Người ta gọi ông là người viết thư thuê cuối cùng.",
                "The last public letter writer",
                "For three decades an old man sat in this post office writing letters for other people. His name was Duong Van Ngo, born in Saigon in 1930. He became an official employee here in 1948, starting with sorting the mail. When he could have retired, in 1990, he asked to stay on at the letter-writing desk. He could read and write Vietnamese, French and English, and he wrote thousands of letters to people all over the world. He finally stopped in 2021, past the age of ninety, and died on the first of August 2023. People called him the last public letter writer.",
                Wikipedia("Dương Văn Ngộ", "D%C6%B0%C6%A1ng_V%C4%83n_Ng%E1%BB%99"), wikipedia)
        ];
    }

    private static PoiStory[] IndependencePalace()
    {
        const string poi = "68609aa7-15af-5aa8-9403-bb95b1778b4b";
        var building = Page("VnExpress", "Bốn năm xây dựng Dinh Độc Lập", "https://vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html");
        var guide = Page("VnExpress", "Cẩm nang du lịch Dinh Độc Lập", "https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html");
        return
        [
            Story("6b40ba30-b364-53ad-8a34-41f356cb6ea6", poi, 1,
                "Người ra lệnh xây không kịp ở",
                "Đây là Dinh Độc Lập. Tòa nhà này ra đời vì một vụ ném bom. Trước đây, ở chỗ này là dinh Norodom, người Pháp hoàn thành năm 1871. Ngày 27 tháng 2 năm 1962, hai phi công của chính quân đội Việt Nam Cộng hòa, Phạm Phú Quốc và Nguyễn Văn Cử, ném bom nơi ở của Tổng thống Ngô Đình Diệm. Cánh trái hư hại nặng đến mức không sửa được, nên ông Diệm cho san bằng và xây dinh mới từ tháng 7 năm đó. Nhưng ông bị giết ngày 2 tháng 11 năm 1963, khi công trình còn dang dở. Dinh khánh thành ngày 31 tháng 10 năm 1966, và người bước vào là Nguyễn Văn Thiệu.",
                "Built by a man who never lived in it",
                "This is the Independence Palace. This building exists because of a bombing. An older palace, Norodom, finished by the French in 1871, used to stand here. On the twenty-seventh of February 1962, two pilots of South Vietnam's own air force, Pham Phu Quoc and Nguyen Van Cu, bombed the home of President Ngo Dinh Diem. The left wing was damaged beyond repair, so Diem had the palace levelled, and work on a new one began that July. But he was killed on the second of November 1963, with the work unfinished. The palace opened on the thirty-first of October 1966, and the man who moved in was Nguyen Van Thieu.",
                building),
            Story("cfceb8e9-169a-5382-a45c-c143662ee4f5", poi, 2,
                "Tòa nhà viết bằng chữ",
                "Hãy nhìn mặt trước của dinh như nhìn một trang giấy. Kiến trúc sư Ngô Viết Thụ, người Việt đầu tiên đoạt giải Khôi nguyên La Mã, thiết kế mặt bằng giống chữ Cát, nghĩa là tốt lành. Những đường nét khác trên tòa nhà cũng được đọc thành chữ Hán: chữ Khẩu, chữ Tam, chữ Vương, chữ Chủ, chữ Hưng, gửi vào đó mong ước về tự do ngôn luận, độc lập và hưng thịnh. Còn bức rèm đá che tầng hai mô phỏng những đốt trúc. Một tòa nhà bê tông rất hiện đại, nhưng nói bằng những ký hiệu rất xưa.",
                "A building written in characters",
                "Look at the front of the palace as if it were a page. The architect, Ngo Viet Thu, was the first Vietnamese to win the Rome Prize. He gave the building a ground plan like the Chinese character for good fortune. Other lines of the building are read as characters too: mouth, three, king, master and rise, carrying wishes for free speech, independence and prosperity. The stone screen across the second floor imitates joints of bamboo. It is a very modern concrete building that speaks in very old signs.",
                building, guide),
            Story("ebc22099-cd8a-5e83-a5be-92b40bdac78a", poi, 3,
                "Dưới chân bạn có một đường hầm",
                "Bên dưới dinh là tầng hầm dài 72,5 mét, do kỹ sư Phan Văn Điền thiết kế. Tường được bọc thép dày năm ly và có hệ thống thông gió riêng. Ở đó có đài phát thanh, tổng đài và phòng giải mã, dùng máy móc do Mỹ viện trợ trong những năm 1960. Khu sâu nhất có tường bê tông dày 1,6 mét, được tính để chịu bom nặng hai tấn. Từ văn phòng ở tầng hai có cầu thang xuống thẳng khu này. Nếu vào tham quan, bạn đi được một phần tầng hầm; riêng khu sâu nhất, theo cẩm nang của VnExpress, chưa mở cho khách.",
                "A bunker beneath your feet",
                "Under the palace lies a basement 72.5 metres long, designed by the engineer Phan Van Dien. Its walls are lined with steel five millimetres thick, and it has its own ventilation. It held a radio station, a telephone exchange and a decoding room, with equipment supplied by the United States in the 1960s. The deepest part has concrete walls 1.6 metres thick, designed to withstand a two-tonne bomb. A staircase leads straight down to it from the office on the second floor. Visitors can walk through part of the basement; the deepest part, according to VnExpress, is not open yet.",
                guide),
            Story("6dd8ed55-f813-5374-b635-77859caeeb19", poi, 4,
                "Hai lần trong tháng Tư",
                "Tháng 4 năm 1975, chiến tranh chạm vào tòa nhà này hai lần. Ngày 8, phi công Nguyễn Thành Trung cất cánh từ Biên Hòa rồi ném bom xuống dinh. Một quả trúng mái, thiệt hại nhẹ, và dấu vết vẫn được đánh dấu trên sân thượng. Trưa ngày 30, xe tăng húc đổ cổng dinh. Tổng thống Dương Văn Minh được đưa bằng xe Jeep đến Đài phát thanh Sài Gòn để tuyên bố đầu hàng. Trong sân, bạn có thể tìm hai chiếc xe tăng mang số 843 và 390, cùng chiếc xe Jeep ấy.",
                "Twice in one April",
                "In April 1975 the war touched this building twice. On the eighth, the pilot Nguyen Thanh Trung took off from Bien Hoa and bombed the palace. One bomb hit the roof and did little damage; the spot is still marked up there. At noon on the thirtieth, tanks broke through the gates. President Duong Van Minh was driven by jeep to the Saigon radio station to announce the surrender. In the grounds you can look for two tanks numbered 843 and 390, and for that jeep.",
                guide)
        ];
    }

    private static PoiStory[] Theatre()
    {
        const string poi = "98746c51-5519-5c15-9218-640a6dd9d6d3";
        var doling = Page("Historic Vietnam (Tim Doling)", "The Municipal Theatre", "https://historicvietnam.com/the-municipal-theatre");
        var wikipedia = Wikipedia("Ho Chi Minh City Opera House", "Ho_Chi_Minh_City_Opera_House");
        return
        [
            Story("2cf502a5-e369-51d5-9ab4-dedbc8242cb4", poi, 1,
                "Nhà hát bị chê là phung phí",
                "Đây là Nhà hát Thành phố. Đêm khai mạc, tháng 1 năm 1900, khách mời có cả hoàng tử Waldemar của Đan Mạch, và trên sân khấu là vở opera La Navarraise của Massenet, lần đầu được diễn ở châu Á. Nhưng không phải ai cũng vỗ tay. Công trình tốn hơn hai triệu rưỡi franc, và nhiều người ở cả Sài Gòn lẫn Pháp cho rằng số tiền ấy nên dùng để xây chợ mới hoặc điện nước. Mười bốn năm sau, thành phố mới có ngôi chợ đó: chợ Bến Thành.",
                "The theatre called a waste of money",
                "This is the Municipal Theatre, also called the Saigon Opera House. Prince Waldemar of Denmark was among the guests at the opening in January 1900, and the opera was Massenet's La Navarraise, performed for the first time in Asia. But not everyone applauded. The building cost more than two and a half million francs, and many people in Saigon and in France said the money should have gone to a new market or to public utilities. The city got that market fourteen years later: Ben Thanh.",
                doling, Page("Saigoneer", "From Swampland to Heartland: The History of Bến Thành Market", "https://saigoneer.com/saigon-heritage/26144-from-swampland-to-heartland-the-history-of-b%E1%BA%BFn-th%C3%A0nh-market")),
            Story("af680f55-49c1-5052-b72e-1a1f8fe67b34", poi, 2,
                "Mặt tiền từng bị lột hoa văn",
                "Những bức tượng và hoa văn trên mặt tiền đã có lúc biến mất. Trong những năm quân Nhật chiếm đóng, chúng bị gỡ bỏ. Vì sao thì tài liệu kể khác nhau. Có nơi viết là để nhà hát trông mới hơn, vì nhiều người chê nó rườm rà. Nhà nghiên cứu Tim Doling thì viết rằng chính quyền thân Vichy muốn xóa biểu tượng của nền Cộng hòa Pháp. Năm 1944, bom của quân Đồng minh lại làm nhà hát hư hại nặng. Phải đến dịp Sài Gòn tròn 300 năm, năm 1998, một phần mặt tiền mới được phục hồi như bạn đang thấy.",
                "The front that lost its decoration",
                "The statues and ornaments on the front once disappeared. They were taken down during the years of the Japanese occupation, and the sources disagree about why. One says it was to make the theatre look newer, because people found it too ornate. The historian Tim Doling writes that the Vichy authorities wanted to remove symbols of the French Republic. In 1944 Allied bombs badly damaged the building as well. Only in 1998, when Saigon turned 300, was part of the front restored to what you see now.",
                doling, wikipedia),
            Story("a3c8c70b-ab2f-5647-bbfc-b2be096842ef", poi, 3,
                "Khi sân khấu thành nghị trường",
                "Có hơn hai mươi năm, trong nhà hát này gần như không ai hát. Sau Hiệp định Genève năm 1954, đây là chỗ ở tạm của những người di cư từ miền Bắc. Rồi tòa nhà được sửa thành nơi họp Quốc hội của Việt Nam Cộng hòa, và từ năm 1967 là Hạ nghị viện. Nơi từng đặt ghế cho khán giả trở thành chỗ ngồi của các dân biểu. Mãi đến cuối những năm 1970, tòa nhà mới trở lại làm nhà hát. Bây giờ, nếu bạn mua vé xem một buổi diễn, bạn đang ngồi trong một nghị trường cũ.",
                "When the stage became a parliament",
                "For more than twenty years hardly anyone sang in this theatre. After the Geneva Agreement of 1954 it gave shelter to people who had moved from the north. Then it was turned into the National Assembly of the Republic of Vietnam, and from 1967 it was the Lower House. Where the audience used to sit, deputies took their places. Only in the late 1970s did the building become a theatre again. If you buy a ticket for a show today, you will be sitting in a former parliament.",
                doling, wikipedia)
        ];
    }

    private static PoiStory Story(
        string id, string poiId, int order, string titleVi, string scriptVi, string titleEn, string scriptEn, params SourceDto[] sources) => new()
    {
        Id = Guid.Parse(id),
        PoiId = Guid.Parse(poiId),
        OrderIndex = order,
        Texts =
        [
            new() { LanguageCode = Languages.Vietnamese, Title = titleVi, Script = scriptVi },
            new() { LanguageCode = Languages.English, Title = titleEn, Script = scriptEn }
        ],
        Sources = [.. sources]
    };
}
