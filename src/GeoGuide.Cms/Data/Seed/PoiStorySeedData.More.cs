using GeoGuide.Cms.Models;
using static GeoGuide.Cms.Data.Seed.SourceSeedData;

namespace GeoGuide.Cms.Data.Seed;

public static partial class PoiStorySeedData
{
    private static PoiStory[] BenThanhMarket()
    {
        const string poi = "9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01";
        var saigoneer = Page("Saigoneer", "From Swampland to Heartland: The History of Bến Thành Market", "https://saigoneer.com/saigon-heritage/26144-from-swampland-to-heartland-the-history-of-b%E1%BA%BFn-th%C3%A0nh-market");
        return
        [
            Story("9e444f1c-ec7a-569e-933d-44b7c7b599fb", poi, 1,
                "Ngôi chợ mọc trên đầm lầy",
                "Đây là chợ Bến Thành. Trước khi có chợ, quanh đây là đầm lầy Bồ Rệt, nơi những người nghèo nhất Sài Gòn dựng lều ở tạm. Chợ cũ khi ấy nằm chỗ khác, bên con kênh nay là đường Nguyễn Huệ, và từng cháy rụi năm 1870. Thành phố bàn chuyện xây chợ mới từ năm 1868, rồi cứ hoãn vì chiến tranh và thiếu tiền. Phải đến cuối tháng 3 năm 1914 chợ mới khai trương, với ba ngày múa lân, xiếc và pháo hoa. Từ lần bàn đầu tiên đến ngày mở cửa là bốn mươi sáu năm.",
                "A market that grew out of a swamp",
                "This is Ben Thanh Market. Before the market, the Boresse swamp lay around here, where the poorest people of Saigon lived in makeshift huts. The old market stood elsewhere, beside a canal that is now Nguyen Hue Street, and it burned down in 1870. The city began to talk about a new market in 1868, then kept putting it off because of war and lack of money. It finally opened at the end of March 1914, with three days of lion dances, circus shows and fireworks. From the first discussion to the opening day took forty-six years.",
                saigoneer),
            Story("3ff08dbb-d1ae-52ea-803a-977c0823b5ac", poi, 2,
                "Những con vật trên bốn cánh cửa",
                "Khi đi vòng quanh chợ, hãy ngước lên phía trên bốn cửa Đông, Tây, Nam, Bắc. Ở đó có những bức phù điêu gốm màu trắng và xanh đồng, vẽ các sản vật được bán trong chợ. Chúng không có từ ngày đầu, mà được gắn vào năm 1952, gần bốn mươi năm sau khi chợ mở. Người vẽ mẫu là ông Lê Văn Mậu, còn thợ gốm Biên Hòa làm ra chúng. Mỗi ngày có hàng nghìn người đi ngang, và rất dễ chỉ nhìn tháp đồng hồ mà bỏ qua các bức gốm này. Thử tìm xem mỗi cửa có những con vật và trái cây nào.",
                "The pictures above the four gates",
                "As you walk around the market, look up above the four gates: east, west, south and north. There you will find ceramic reliefs in white and copper blue, showing the produce sold inside. They were not there from the start. They were added in 1952, almost forty years after the market opened. Le Van Mau designed them, and potters from Bien Hoa made them. Thousands of people walk past every day, and it is easy to look only at the clock tower and miss them. Try to find out what is shown above each gate.",
                saigoneer, Wikipedia("Bến Thành Market", "B%E1%BA%BFn_Th%C3%A0nh_Market")),
            Story("e4a9ce5a-6519-5a72-ba7b-c60dc54249a2", poi, 3,
                "Cô gái mười lăm tuổi",
                "Quảng trường trước chợ mang tên một cô gái: Quách Thị Trang. Ngày 25 tháng 8 năm 1963, cô tham gia cuộc biểu tình của học sinh, sinh viên ngay tại đây và bị cảnh sát bắn chết. Cô mới mười lăm tuổi. Một năm sau, sinh viên Sài Gòn góp công dựng tượng bán thân của cô gần chỗ cô ngã xuống. Sau ngày thống nhất, quảng trường được đặt theo tên cô. Cuối năm 2014, bức tượng được dời sang công viên Lý Tự Trọng để lấy chỗ xây nhà ga metro. Nếu xuống ga Bến Thành hôm nay, bạn đang đi bên dưới nơi câu chuyện ấy xảy ra.",
                "The girl who was fifteen",
                "The square in front of the market carries the name of a girl: Quach Thi Trang. On the twenty-fifth of August 1963 she joined a student demonstration right here and was shot dead by police. She was fifteen. A year later the Saigon Students Association put up a bust of her near the place where she fell. After reunification the square was given her name. At the end of 2014 the bust was moved to Ly Tu Trong Park, to make room for the metro station. If you go down into Ben Thanh station today, you walk beneath the place where it happened.",
                Page("Saigoneer", "Saigon's Famous Streets and Squares: Quách Thị Trang Square", "https://saigoneer.com/saigon-heritage/4918-saigon-s-famous-streets-and-squares-quach-th-trang-square"))
        ];
    }

    private static PoiStory[] CityMuseum()
    {
        const string poi = "a76542f8-e34f-45ee-96c9-0e3961c4ca30";
        var wikipedia = Wikipedia("Museum of Ho Chi Minh City", "Museum_of_Ho_Chi_Minh_City");
        return
        [
            Story("1c49bcd3-b601-50bb-b742-c79760a281ca", poi, 1,
                "Bảo tàng phải chờ gần chín mươi năm",
                "Đây là Bảo tàng Thành phố Hồ Chí Minh. Tòa nhà này được kiến trúc sư Foulhoux thiết kế để làm bảo tàng thương mại, trưng bày hàng hóa Nam Kỳ. Nhưng vừa xây xong năm 1890, nó đã thành nơi ở của Thống đốc. Từ đó chủ nhà thay đổi liên tục. Riêng năm 1945, tòa nhà lần lượt qua tay người Pháp, người Nhật, chính phủ thân Nhật, Việt Minh, quân Anh, rồi lại người Pháp. Sau này nơi đây là dinh Gia Long, rồi Tòa án Tối cao. Phải đến năm 1978, tòa nhà mới thật sự là bảo tàng, đúng như dự định ban đầu.",
                "The museum that waited almost ninety years",
                "This is the Museum of Ho Chi Minh City. The architect Foulhoux designed this building as a trade museum, to show the goods of southern Vietnam. But as soon as it was finished, in 1890, it became the home of the Governor. After that its occupants kept changing. In 1945 alone it passed from the French to the Japanese, to a government backed by Japan, to the Viet Minh, to the British, and back to the French. Later it was Gia Long Palace, and then the Supreme Court. Only in 1978 did it really become a museum, as first intended.",
                wikipedia),
            Story("a438a632-033c-515b-addd-f54efbd9e209", poi, 2,
                "Căn hầm và cuộc chạy trốn",
                "Bên dưới tòa nhà có một căn hầm bê tông, sâu bốn mét, tường dày khoảng một mét, chia thành sáu phòng. Tổng thống Ngô Đình Diệm cho đào hầm từ tháng 5 năm 1962, sau khi nơi ở của ông bị ném bom. Hầm xong tháng 10 năm 1963, vừa kịp cho cuộc đảo chính ngày 1 tháng 11. Đêm đó, ông Diệm và em trai Ngô Đình Nhu rời khỏi đây, chạy vào Chợ Lớn, rồi bị giết hôm sau. Nhiều nơi kể rằng hai người đi qua căn hầm này. Nhưng nhà nghiên cứu Tim Doling, khi viết về các đường hầm của dinh, không khẳng định điều đó.",
                "The bunker and the escape",
                "Under this building there is a concrete bunker, four metres deep, with walls about a metre thick and six rooms. President Ngo Dinh Diem had it dug from May 1962, after his residence was bombed. It was finished in October 1963, just before the coup of the first of November. That night Diem and his brother Ngo Dinh Nhu left this building for Cholon, and they were killed the next day. Many accounts say the brothers went out through this bunker. But the historian Tim Doling, writing about the tunnels of the palace, does not say that they did.",
                Page("VnExpress International", "Saigon's secret underground bunker in a 100-year-old building", "https://e.vnexpress.net/news/travel-life/saigon-s-secret-underground-bunker-in-a-100-year-old-building-3845028.html"),
                Page("Historic Vietnam (Tim Doling)", "Ngo Dinh Diem's Secret Tunnels", "https://historicvietnam.com/saigons-mystery-tunnels"), wikipedia),
            Story("d5e7bbf3-3f88-5ca5-b7c5-b0bb515b3f8d", poi, 3,
                "Gà ban ngày, cú ban đêm",
                "Hãy đứng lùi lại và nhìn kỹ mặt tiền. Giữa những cột kiểu Tây, người ta đắp hình con gà, tượng trưng cho ban ngày, và con cú, tượng trưng cho ban đêm. Quanh đó còn có hoa lá, chim và thằn lằn, bên cạnh các biểu tượng trong thần thoại Hy Lạp. Còn phần mái lại mang dáng dấp phương Đông. Tòa nhà nhìn từ xa rất nghiêm trang, nhưng càng lại gần càng giống một khu vườn bằng vữa. Bạn thử tìm con thằn lằn xem.",
                "Roosters for the day, owls for the night",
                "Step back and look closely at the front. Among the European columns there are roosters, which stand for the day, and owls, which stand for the night. Around them are flowers, plants, birds and lizards, next to symbols from Greek mythology. The roof, on the other hand, follows eastern models. From far away the building looks solemn, but the closer you come, the more it resembles a garden made of plaster. See if you can find a lizard.",
                wikipedia)
        ];
    }

    private static PoiStory[] TaoDanPark()
    {
        const string poi = "5807657e-240d-42cb-b6e8-b46fd35652ce";
        var wikipedia = Wikipedia("Tao Đàn Park", "Tao_%C4%90%C3%A0n_Park");
        return
        [
            Story("6cad8743-a04d-5e2b-aaa8-694de7b8c3b3", poi, 1,
                "Khu vườn của quan lớn",
                "Đây là công viên Tao Đàn. Khoảng mười héc ta cây xanh này vốn là vườn sau của dinh Toàn quyền, nơi nay là Dinh Độc Lập. Khi vườn được tách khỏi dinh, người Pháp gọi nó là Vườn Thành phố. Người Sài Gòn thì gọi theo cách của mình: vườn Ông Thượng, vì chỗ ở của quan lớn hay được gọi là chỗ của quan Thượng. Cũng có người gọi là vườn Bờ Rô, có lẽ đọc trại từ một chữ tiếng Pháp chỉ khoảng sân có mái che. Cái tên Tao Đàn chỉ có sau khi thời thuộc địa chấm dứt.",
                "The garden of the high official",
                "This is Tao Dan Park. These ten hectares of green used to be the back garden of the Governor's palace, where the Independence Palace stands today. When the garden was separated from the palace, the French called it the City Garden. People in Saigon had their own name: Ong Thuong Garden, because the homes of high officials were often called the place of Quan Thuong. Others said Bo Ro Garden, perhaps from a French word for a covered yard. The name Tao Dan came only after colonial times had ended.",
                wikipedia),
            Story("84d4c2a9-1b36-556e-b57b-57dd17c8b00d", poi, 2,
                "Sân bóng đạt chuẩn duy nhất",
                "Năm 1902, một góc khu vườn này thành câu lạc bộ thể thao của người Pháp, có hồ bơi, sân quần vợt và sân bóng đá. Thời đó, đây là sân bóng duy nhất ở Sài Gòn đủ chuẩn để đón các đội nước ngoài. Trước đó vài năm, trong vườn còn có trụ sở hội yêu nhạc và hội Tam Điểm. Ngày nay, câu lạc bộ cũ là Cung Văn hóa Lao động. Trong công viên còn có đền thờ vua Hùng, xây năm 1992, và một ngôi mộ cổ. Tương truyền đó là mộ ông Lâm Tam Lang, mất năm 1795, nhưng tài liệu của thành phố lại ghi mộ xây năm 1895.",
                "The only proper football pitch",
                "In 1902 one corner of this garden became a French sports club, with a swimming pool, tennis courts and a football pitch. At that time it was the only pitch in Saigon good enough to host teams from abroad. A few years earlier a music society and the Freemasons had also set up in the garden. Today the old club is the Labour Culture Palace. The park also holds a temple to the Hung Kings, built in 1992, and an old tomb. Tradition says it belongs to Lam Tam Lang, who died in 1795, but the city's own list says the tomb was built in 1895.",
                wikipedia)
        ];
    }

    private static PoiStory[] CityHall()
    {
        const string poi = "6e885a0f-7f5e-5873-9063-32bb355f783b";
        var trier = Page("Augustus in Saigon (Đại học Trier)", "Ho Chi Minh City Hall", "https://augustusinsaigon.uni-trier.de/exhibits/show/architecture/ho-chi-minh-city-hall");
        var vnexpress = Page("VnExpress International", "Multicultural splendor of centenarian HCMC landmark", "https://e.vnexpress.net/photo/places/multicultural-splendor-of-centenarian-hcmc-landmark-4193620.html");
        var wikipedia = Wikipedia("Ho Chi Minh City Hall", "Ho_Chi_Minh_City_Hall");
        return
        [
            Story("f93bd59e-97a3-52b5-80c5-6a40e53ceebe", poi, 1,
                "Tòa nhà chờ một con kênh cạn",
                "Đây là trụ sở Ủy ban nhân dân Thành phố. Người Pháp muốn xây tòa thị chính ở đây từ những năm 1870, nhưng đất quá lầy, không đặt móng được. Trước mặt khi đó không phải đại lộ, mà là một con kênh. Phải đợi kênh lấp xong, đến năm 1898 họ mới khởi công, và đến năm 1909 mới khánh thành, đúng dịp năm mươi năm người Pháp có mặt ở Sài Gòn. Người dân không gọi tên Tây mà gọi là Dinh Xã Tây. Bây giờ tòa nhà vẫn là nơi làm việc của thành phố, và mở cửa đón khách vào cuối tuần cuối mỗi tháng.",
                "The building that waited for a canal to go",
                "This is the city's People's Committee, the old City Hall. The French wanted to build here from the 1870s, but the ground was too muddy for foundations. In front there was no boulevard then, but a canal. Only after it was filled in could work begin, in 1898. It opened in 1909, in time for fifty years of French presence in Saigon. Local people ignored the French name and called it Dinh Xa Tay. The city still works here today, and visitors are let in on the last weekend of each month.",
                wikipedia, trier),
            Story("30ec6c1a-36cb-5724-9ebe-d94b5fcb65eb", poi, 2,
                "Cô gái Pháp trên nóc nhà",
                "Hãy nhìn lên phía trên cao, giữa mặt tiền. Người phụ nữ ở đó là Marianne, biểu tượng của nước Pháp, đứng cùng hai đứa trẻ và hai con sư tử. Hai bên còn có hai tượng Marianne khác. Bên trái, bà đội vòng nguyệt quế, một tay cầm bánh lái tàu, một tay đặt lên chiếc bình đang rót nước. Bên phải, bà cầm gươm và khiên, trên mũ có con gà trống, một biểu tượng khác của nước Pháp. Người trang trí tòa nhà cũng thay đổi giữa chừng: nghệ sĩ Ruffier làm trước, rồi ông Bonnet thay vào năm 1907.",
                "The French lady on the roof",
                "Look up at the middle of the front. The woman there is Marianne, the symbol of France, with two children and two lions. On either side is another Marianne. The one on the left wears a laurel wreath, with one hand on a ship's rudder and the other on a vase pouring water. The one on the right holds a sword and a shield, and on her helmet sits a rooster, another symbol of France. The decorators changed halfway too: an artist named Ruffier began the work, and Bonnet took over in 1907.",
                trier, vnexpress, wikipedia),
            Story("606e4802-e576-5b4b-bf24-86e1533df99a", poi, 3,
                "Người phụ nữ đeo quá nhiều trang sức",
                "Bạn thấy tòa nhà này đẹp hay rườm rà? Lúc mới xong, nhiều người Việt không hề thích nó. Họ bực vì tiền xây quá tốn, một triệu rưỡi franc. Báo chí trong thành phố chê tòa nhà lố bịch, kém thẩm mỹ, còn tượng trên mặt tiền thì người xem chẳng hiểu muốn nói gì. Kiến trúc sư lấy cảm hứng từ tòa thị chính Paris, rồi gom vào đây đủ kiểu trang trí của châu Âu. Vì vậy nó từng bị ví như một người phụ nữ đeo quá nhiều trang sức. Hơn một trăm năm sau, chính tòa nhà bị chê ấy lại là nơi người ta đứng chụp ảnh. Lần đầu tiên nó mở cửa cho công chúng vào xem là dịp 30 tháng 4 năm 2023.",
                "The lady with too much jewellery",
                "Do you find this building beautiful, or overdone? When it was new, many Vietnamese people did not like it at all. They were annoyed by the cost, one and a half million francs. The local press called it grotesque and in bad taste, and few could tell what the statues on the front were meant to say. The architect took the idea from the city hall of Paris and added decoration in many European styles. So it was once compared to a woman wearing too much jewellery. More than a hundred years later, the building they mocked is where people stop to take photos. It first opened to the public at the end of April 2023.",
                wikipedia,
                Page("VnExpress", "Kiến trúc đa văn hóa trong công trình 110 tuổi của Sài Gòn", "https://vnexpress.net/kien-truc-da-van-hoa-trong-cong-trinh-110-tuoi-cua-sai-gon-3910549.html"))
        ];
    }

    private static PoiStory[] NguyenHueStreet()
    {
        const string poi = "94e395f5-92b3-5a2e-85c2-cd1fc7140366";
        var wikipedia = Wikipedia("Nguyễn Huệ Boulevard", "Nguy%E1%BB%85n_Hu%E1%BB%87_Boulevard");
        return
        [
            Story("d2234bd4-de77-50de-9b14-4393a1ba025f", poi, 1,
                "Bạn đang đi bộ trên một con kênh",
                "Đây là phố đi bộ Nguyễn Huệ. Ngày xưa, chỗ này phải đi bằng ghe. Nơi đây từng là Kinh Lớn, con kênh nối thành Sài Gòn với sông, và chợ trung tâm nằm ngay trên bờ. Đến thời Pháp, kênh bốc mùi nặng đến mức dân hai bên đòi lấp đi. Thành phố bàn suốt mười tám năm, rồi mới lấp vào năm 1886 và 1887. Con đường mới mang tên một đô đốc Pháp, Charner. Năm 1955, nó được đổi thành Nguyễn Huệ. Từ cuối tháng 4 năm 2015, lòng đường thành quảng trường cho người đi bộ.",
                "You are walking on a canal",
                "This is Nguyen Hue walking street. Long ago you would have needed a boat here. This was the Grand Canal, which linked the citadel of Saigon to the river, and the central market stood on its bank. In French times it smelled so bad that the people living beside it asked for it to be filled in. The city discussed this for eighteen years, and filled it in only in 1886 and 1887. The new road was named after a French admiral, Charner. In 1955 it became Nguyen Hue. Since the end of April 2015 the middle has been a square for people on foot.",
                wikipedia),
            Story("d3c8a9cd-debb-5596-aa8f-ca1f2b368287", poi, 2,
                "Con đường biến thành hoa",
                "Mỗi dịp Tết, con đường này đổi hẳn dáng vẻ. Hồi thế kỷ hai mươi, cuối năm âm lịch, người bán hoa từ bến Bạch Đằng lên đây họp chợ hoa. Sau năm 2003, chợ hoa được dời sang công viên 23 tháng 9. Rồi từ năm 2004, thành phố bắt đầu trang trí cả con đường bằng hoa trong những ngày Tết, và cái tên đường hoa Nguyễn Huệ ra đời. Chỉ có một năm đường hoa phải đi ở nhờ: Tết 2015, nó dời sang đường Hàm Nghi, vì nơi này đang được đào lên để làm phố đi bộ.",
                "The street that turns into flowers",
                "Every Lunar New Year this street changes completely. In the twentieth century flower sellers came up from Bach Dang Quay to hold a market here at the end of the lunar year. After 2003 the flower market moved to the 23 September Park. Then, from 2004, the city began to decorate the whole street with flowers for Tet, and the name Nguyen Hue flower street was born. Once it had to move away: for Tet 2015 it was held on Ham Nghi Boulevard, because this street was being rebuilt for walkers.",
                wikipedia),
            Story("019cdb7d-3f92-5214-a799-5167e06ae82f", poi, 3,
                "Góc phố từng bán xe hơi",
                "Hãy tìm khách sạn Rex, ở góc Nguyễn Huệ và Lê Lợi. Năm 1927, góc này là một phòng trưng bày xe hơi. Chủ là ông Bainier, người bán xe Citroën ở Đông Dương. Về sau, vợ chồng ông Ưng Thi biến nơi đây thành khu Rex, có rạp chiếu phim và phòng khiêu vũ. Các nguồn kể không giống nhau: nhà nghiên cứu Tim Doling nói nhà cũ bị dỡ đi xây lại, còn Wikipedia nói nó được sửa sang. Trong chiến tranh, quân đội Mỹ họp báo hằng ngày tại Rex. Nhiều phóng viên thấy các sĩ quan lạc quan quá mức, nên họ đặt cho buổi họp một cái tên mỉa mai: trò hề lúc năm giờ.",
                "The corner that used to sell cars",
                "Look for the Rex Hotel, on the corner of Nguyen Hue and Le Loi. In 1927 this corner was a car showroom. It belonged to Mr Bainier, who sold Citroën cars in Indochina. Later Mr and Mrs Ung Thi turned the place into the Rex, with cinemas and a dance hall. The sources do not agree on how: the historian Tim Doling says the old building was pulled down, while Wikipedia says it was renovated. During the war the American military held its daily press conference at the Rex. Many reporters found the officers far too optimistic, so they gave the event a mocking name: the Five O'Clock Follies.",
                Wikipedia("Rex Hotel", "Rex_Hotel"),
                Page("Saigoneer", "Icons of Old Saigon: Établissements Bainier Auto Hall", "https://saigoneer.com/saigon-heritage/3697-icons-of-old-saigon-etablissements-bainier-auto-hall"))
        ];
    }

    private static PoiStory[] FineArtsMuseum()
    {
        const string poi = "df4602d3-e78b-5782-9989-7790e997320b";
        var wikipedia = Wikipedia("Ho Chi Minh City Museum of Fine Arts", "Ho_Chi_Minh_City_Museum_of_Fine_Arts");
        var life = Page("TheSmartLocal Vietnam", "The life story of Hui Bon Hoa, fondly known as Uncle Hỏa", "https://thesmartlocal.com/vietnam/hui-bon-hoa/");
        return
        [
            Story("d4d549a6-6ec8-5307-ace7-8afd4bb6a5d7", poi, 1,
                "Nhà của chú Hỏa",
                "Đây là Bảo tàng Mỹ thuật, trước kia là nhà của gia đình Hui Bon Hoa, người Sài Gòn gọi là chú Hỏa. Ông sinh năm 1845 ở Hạ Môn, Trung Quốc. Người ta kể ông đi nhặt giấy vụn rồi tìm thấy túi vàng trong một chiếc ghế cũ, nhưng đó chỉ là truyền thuyết. Theo nhà nghiên cứu Tim Doling, ông bắt đầu bằng việc làm cho công ty Ogliastro. Từ tiệm cầm đồ, ông chuyển sang mua bán nhà đất và thành một trong những người giàu nhất miền Nam. Ông mất năm 1901, nên chưa từng thấy tòa nhà này: nó được xây từ năm 1929 đến 1934.",
                "Uncle Hoa's house",
                "This is the Museum of Fine Arts, once the home of the Hui Bon Hoa family. Saigon knew the founder as Uncle Hoa. He was born in Xiamen, China, in 1845. People say he collected scrap cardboard and found a bag of gold inside an old sofa, but that is only a legend. According to the historian Tim Doling, he began by working for a company called Ogliastro. From pawnshops he moved into property and became one of the richest men in the south. He died in 1901, so he never saw this house: it was built between 1929 and 1934.",
                life, wikipedia),
            Story("b206b593-4624-5f57-9bca-e6a5ad314363", poi, 2,
                "Con ma nhà họ Hứa",
                "Tòa nhà này có một câu chuyện ma nổi tiếng. Người ta kể rằng cô con gái út của chú Hỏa mắc bệnh phong, bị gia đình giấu trong một căn phòng cho đến khi mất, và hồn cô vẫn quay về. Chuyện hấp dẫn đến mức được dựng thành phim năm 1973. Nhưng đây chỉ là lời đồn: chưa có gì chứng minh, và gia đình họ Hứa chưa bao giờ lên tiếng. Cũng nên nhớ rằng chú Hỏa mất gần ba mươi năm trước khi tòa nhà này được xây. Còn thứ có thật là chiếc thang máy cổ trong sảnh lớn, ngay trước cầu thang.",
                "The ghost of the Hua family",
                "This house has a famous ghost story. People say that Uncle Hoa's youngest daughter fell ill with leprosy, that her family hid her in a room until she died, and that her spirit still returns. The story was so gripping that it became a film in 1973. But it is only a rumour: nothing has ever proved it, and the family has never spoken about it. Remember too that Uncle Hoa died almost thirty years before this house was built. What is real is the old lift in the main hall, right in front of the staircase.",
                Page("TheSmartLocal Vietnam", "Debunking the myths surrounding the ghost of the Hứa family", "https://thesmartlocal.com/vietnam/ghost-of-hua-family/"),
                Page("TheSmartLocal Vietnam", "Ho Chi Minh City Fine Arts Museum, the mansion of Hui Bon Hoa", "https://thesmartlocal.com/vietnam/hcmc-city-fine-arts-museum/")),
            Story("fa5018b5-8c56-5fd3-a205-dc55c773ff0a", poi, 3,
                "Bức tranh vẽ suốt hai mươi năm",
                "Tác phẩm nổi tiếng nhất của bảo tàng là một bức sơn mài khổ lớn: Vườn xuân Trung Nam Bắc. Họa sĩ Nguyễn Gia Trí bắt đầu vẽ năm 1969, và đến năm 1989 mới xong, tròn hai mươi năm. Năm 1991, thành phố mua bức tranh với giá một trăm nghìn đô la Mỹ rồi trao cho bảo tàng. Sau này tranh được công nhận là bảo vật quốc gia. Rồi đến một chuyện buồn: năm 2019, báo chí đưa tin tranh bị hư hại vì một lần làm vệ sinh. Theo báo cáo của các chuyên gia, người ta đã dùng nước rửa chén và giấy nhám, làm hỏng lớp sơn bên ngoài. Trước khi vào xem, bạn nên hỏi nhân viên xem tranh có đang được trưng bày không.",
                "The painting that took twenty years",
                "The museum's most famous work is a large lacquer painting called Spring Garden of the Centre, South and North. The artist Nguyen Gia Tri began it in 1969 and finished it only in 1989, twenty years later. In 1991 the city bought it for one hundred thousand US dollars and gave it to the museum. Later it was named a national treasure. Then came a sad chapter: in 2019 the press reported that it had been damaged by a cleaning. According to the experts' report, washing-up liquid and sandpaper were used, and the outer lacquer was spoiled. Before you go in, ask the staff whether the painting is on display.",
                Page("VietnamPlus", "Bức tranh 'Vườn xuân Trung Nam Bắc' bị hư hỏng do công tác vệ sinh?", "https://www.vietnamplus.vn/buc-tranh-vuon-xuan-trung-nam-bac-bi-hu-hong-do-cong-tac-ve-sinh-post565758.vnp"),
                Page("VietNamNet", "Lacquer masterpiece damaged by improper cleaning: experts", "https://vietnamnet.vn/en/lacquer-masterpiece-damaged-by-improper-cleaning-experts-528594.html"))
        ];
    }

    private static PoiStory[] HistoryMuseum()
    {
        const string poi = "a406bbbb-c440-5f35-a6d9-af518425321e";
        var vnexpress = Page("VnExpress", "Bảo tàng đầu tiên ở Sài Gòn", "https://vnexpress.net/bao-tang-dau-tien-o-sai-gon-3974427.html");
        return
        [
            Story("79a88a53-8d6f-57aa-bea6-61e92222f2da", poi, 1,
                "Bát quái trên nóc bảo tàng",
                "Đây là Bảo tàng Lịch sử, bảo tàng đầu tiên của Sài Gòn, mở cửa ngày 1 tháng 1 năm 1929. Khi đó nó mang tên một thống đốc Pháp, Blanchard de la Brosse. Người thiết kế, ông Delaval, cũng là người Pháp, nhưng hãy nhìn khối tháp ở giữa: nó có tám cạnh, gợi hình bát quái trong Kinh Dịch. Trên đỉnh là bốn quả cầu chồng lên nhau, còn các góc mái cong lên theo dáng rồng. Đó là lối kiến trúc pha trộn được ưa chuộng ở Việt Nam trong khoảng từ năm 1920 đến 1945. Bên trong có hơn bốn mươi nghìn hiện vật.",
                "Eight trigrams on the roof",
                "This is the Museum of History, the first museum in Saigon, opened on the first of January 1929. It was then named after a French governor, Blanchard de la Brosse. The architect, Delaval, was French too, but look at the tower in the middle: it has eight sides, recalling the eight trigrams of the Book of Changes. Four balls are stacked on top, and the corners of the roofs curl up like dragons. This mixed style was popular in Vietnam between about 1920 and 1945. Inside are more than forty thousand objects.",
                vnexpress, Wikipedia("Ho Chi Minh City Museum of History", "Ho_Chi_Minh_City_Museum_of_History")),
            Story("962eab49-5ae9-5581-8769-974a455cd1cc", poi, 2,
                "Người phụ nữ ở phòng số 15",
                "Trong bảo tàng này có một người phụ nữ nằm yên từ thời nhà Nguyễn. Năm 1994, khi khai quật một ngôi mộ cổ ở Xóm Cải, Quận 5, người ta thấy thi thể bà còn gần như nguyên vẹn. Bà khoảng sáu mươi tuổi, cao một mét rưỡi, quấn trong nhiều lớp vải và ngâm trong một dung dịch màu nâu đỏ. Theo bảo tàng, bà tên Trần Thị Hiệu. Bà mất năm nào thì chưa chắc: bia mộ chỉ ghi năm Kỷ Tỵ, và bảo tàng đoán là 1869, kèm một dấu hỏi. Bà được chôn cùng nhẫn, vòng tay, chuỗi hạt và một đôi giày. Nếu vào xem, xin hãy giữ yên lặng.",
                "The woman in room 15",
                "In this museum lies a woman who has been at rest since the Nguyen dynasty. In 1994, when an old tomb was excavated in Xom Cai, District 5, her body was found almost intact. She was about sixty years old and one and a half metres tall, wrapped in many layers of cloth and soaked in a reddish-brown liquid. According to the museum, her name was Tran Thi Hieu. The year of her death is uncertain: the stone only says the Year of the Snake, and the museum suggests 1869, with a question mark. She was buried with rings, bracelets, a string of beads and a pair of shoes. If you visit her, please keep quiet.",
                Page("Bảo tàng Lịch sử TP.HCM", "Room 15: The mummified body of Xom Cai", "https://www.baotanglichsutphcm.com.vn/en-US/room-15-mummified-body-of-xom-cai"),
                Page("VietNamNet", "The perfect mummy of a female Vietnamese aristocrat", "https://vietnamnet.vn/en/the-perfect-mummy-of-a-female-vietnamese-aristocrat-E166343.html"))
        ];
    }

    private static PoiStory[] DragonHouse()
    {
        const string poi = "edc288ca-a186-5d0e-8d75-7bbe01bbe825";
        var znews = Page("Znews", "Nguồn gốc tên gọi Bến Nhà Rồng", "https://znews.vn/nguon-goc-ten-goi-ben-nha-rong-post1595414.html");
        var vtc = Page("VTC News", "Bến Nhà Rồng có từ bao giờ, vì sao có cái tên này?", "https://vtcnews.vn/ben-nha-rong-co-tu-bao-gio-vi-sao-co-cai-ten-nay-ar1033914.html");
        return
        [
            Story("c4bf51ec-e001-56f9-a066-2b36fc2defc7", poi, 1,
                "Hai con rồng của hãng tàu Pháp",
                "Đây là Bến Nhà Rồng. Hãy nhìn lên nóc: hai con rồng men xanh chầu vào giữa, kiểu lưỡng long chầu nguyệt thường thấy ở đình chùa. Lạ ở chỗ chủ nhà lại là một hãng tàu biển của Pháp. Họ xây trụ sở này trong hai năm 1862 và 1863. Ở giữa hai con rồng ban đầu là một phù hiệu hình vương miện, về sau được thay bằng mỏ neo và đầu ngựa. Và người dân cứ nhìn mái mà gọi: Nhà Rồng.",
                "Two dragons for a French shipping line",
                "This is Nha Rong, the Dragon House. Look up at the roof: two green dragons face the centre, as they do on Vietnamese temples. The odd thing is that the owner was a French shipping company. It built these headquarters in 1862 and 1863. Between the dragons there was at first a badge shaped like a crown; later it was replaced by an anchor and a horse's head. And local people looked at the roof and simply called it the Dragon House.",
                vtc, znews),
            Story("b1b9f7da-2ee5-5ab4-af76-10abb26c443f", poi, 2,
                "Chuyến tàu ngày 5 tháng 6",
                "Ngày 5 tháng 6 năm 1911, một thanh niên tên Nguyễn Tất Thành rời bến cảng này trên con tàu Pháp Amiral de Latouche-Tréville. Ba mươi năm sau anh mới trở về nước, và cả thế giới biết đến anh với tên Hồ Chí Minh. Vì chuyến đi đó, năm 1979 tòa nhà trở thành khu lưu niệm, nay là bảo tàng mang tên ông. Còn cảng thì đã dời đi: từ năm 2016, bến cảng Nhà Rồng và Khánh Hội chuyển về Hiệp Phước, trả lại cho thành phố hơn ba mươi hai héc ta đất ven sông.",
                "The ship of the fifth of June",
                "On the fifth of June 1911 a young man named Nguyen Tat Thanh left this port on a French ship, the Amiral de Latouche-Tréville. He did not come home for thirty years, and by then the world would know him as Ho Chi Minh. Because of that journey the building became a memorial in 1979, and today it is a museum that bears his name. The port itself has moved away: from 2016 the Nha Rong and Khanh Hoi docks went to Hiep Phuoc, returning more than thirty-two hectares of riverside land to the city.",
                Wikipedia("Dragon House (Ho Chi Minh City)", "Dragon_House_(Ho_Chi_Minh_City)"), znews, vtc)
        ];
    }

    private static PoiStory[] MongBridge()
    {
        const string poi = "b263eb11-a1ac-5457-bb87-4c30597cd507";
        return
        [
            Story("4a34a172-0df4-5c2f-83c3-3e4e90152b4e", poi, 1,
                "Đây mới là Eiffel thật",
                "Đây là Cầu Mống. Nhiều người nghe rằng Bưu điện Sài Gòn là của Eiffel, nhưng công trình thật của hãng Eiffel lại ở ngay đây, và ít ai để ý. Cây cầu sắt một nhịp này được xây trong hai năm 1881 và 1882, cho một hãng tàu biển Pháp, bảy năm trước khi tháp Eiffel ra đời ở Paris. Theo nhà nghiên cứu Tim Doling, đây là công trình lớn duy nhất của Eiffel còn lại ở Việt Nam. Khi làm hầm sông Sài Gòn, người ta tháo cả cây cầu ra, rồi lắp lại thành cầu cho người đi bộ. Tên Cầu Mống đến từ dáng cong như cầu vồng.",
                "This is the real Eiffel",
                "This is Mong Bridge. Many people are told that the Saigon Post Office is by Eiffel, but the real work of Eiffel's company is right here, and few people notice it. This single-arch iron bridge was built in 1881 and 1882 for a French shipping line, seven years before the Eiffel Tower rose in Paris. According to the historian Tim Doling, it is the only major work by Eiffel that survives in Vietnam. When the tunnel under the Saigon River was built, the whole bridge was taken apart and later put back as a footbridge. Its name means rainbow, after its curve.",
                Page("Historic Vietnam (Tim Doling)", "The rainbow bridge: a true Eiffel classic", "https://www.historicvietnam.com/the-rainbow-bridge-a-true-eiffel-classic/"),
                Page("Historic Vietnam (Tim Doling)", "Debunking the Eiffel myth", "https://www.historicvietnam.com/debunking-the-eiffel-myth/"),
                Wikipedia("Mong Bridge", "Mong_Bridge"))
        ];
    }

    private static PoiStory[] TurtleLake()
    {
        const string poi = "b14350c2-9d7a-59a0-badd-a8551735b4cc";
        var tuoitre = Page("Tuổi Trẻ", "Sài Gòn, những vòng xoay ký ức, kỳ 9: Hồ Con Rùa", "https://tuoitre.vn/sai-gon-nhung-vong-xoay-ky-uc-ky-9-ho-con-rua-chien-tranh-va-hoa-hong-tinh-yeu-202110181011457.htm");
        var saigoneer = Page("Saigoneer", "From Vauban Citadel to Modernist Icon: The History of Hồ Con Rùa", "https://saigoneer.com/saigon-heritage/26145-from-vauban-citadel-to-modernist-icon-the-history-of-h%E1%BB%93-con-r%C3%B9a-turtle-lake");
        return
        [
            Story("e0388f16-55f3-5c37-8adf-f2b4dcc7f01d", poi, 1,
                "Hồ Con Rùa không còn rùa",
                "Đây là Hồ Con Rùa. Đừng mất công tìm, vì con rùa không còn nữa. Nó từng bằng đồng, cõng một tấm bia đá, giống những con rùa ở Văn Miếu. Năm 1976, một vụ nổ phá hủy nó, và đến nay không rõ ai đã làm. Con rùa mất, nhưng cái tên ở lại, dù tên chính thức của nơi này là Công trường Quốc tế. Công trình giữa hồ là của kiến trúc sư Nguyễn Kỳ, khánh thành năm 1969. Hãy thử đi trên những lối cầu uốn lượn băng qua mặt nước.",
                "Turtle Lake has no turtle",
                "This is Turtle Lake. Do not bother to look for the turtle, because it is gone. It was made of bronze and carried a stone slab, like the turtles at the Temple of Literature. In 1976 an explosion destroyed it, and nobody knows for certain who did it. The turtle vanished but the name stayed, although the official name is International Square. The structure in the middle is by the architect Nguyen Ky and was unveiled in 1969. Try walking along the curving paths that cross the water.",
                saigoneer, tuoitre, Wikipedia("Turtle Lake (Ho Chi Minh City)", "Turtle_Lake_(Ho_Chi_Minh_City)")),
            Story("e8aa60da-012b-5df2-90d4-8892b575fdf7", poi, 2,
                "Tin đồn trấn yểm",
                "Người Sài Gòn có một lời đồn về hồ này. Họ kể rằng con rùa đồng được đặt ở đây để trấn yểm, giữ cho chiếc ghế tổng thống của ông Nguyễn Văn Thiệu được vững. Khi báo Tuổi Trẻ tìm hiểu, giáo sư Đỗ Văn Ninh nói ông không tin giả thuyết đó. Lịch sử thật của chỗ này cũng đủ ly kỳ. Trước đây ở giữa vòng xoay là một tháp nước. Sau khi dỡ tháp, người Pháp dựng tượng ba người lính, và dân quanh vùng gọi luôn là Công trường Ba Hình. Đến những năm 1960, tượng cũng bị kéo đổ.",
                "The rumour of a spell",
                "Saigon has a rumour about this lake. People say the bronze turtle was placed here as a charm, to keep President Nguyen Van Thieu safely in his chair. When the newspaper Tuoi Tre looked into it, Professor Do Van Ninh said he did not believe that theory. The true history is strange enough. A water tower used to stand in the middle of the roundabout. After it was taken down, the French put up a statue of three soldiers, and people nearby called the place Three-Figure Square. In the 1960s that statue was pulled down as well.",
                tuoitre, saigoneer),
            Story("8ba9f3f8-9c14-5939-8bf8-990bb84cdd16", poi, 3,
                "Nơi cả thành phố lấy nước",
                "Trước khi có hồ, đây là nơi Sài Gòn lấy nước uống. Theo nhà nghiên cứu Tim Doling, năm 1877, khi đào móng Nhà thờ Đức Bà, thợ gặp một mạch nước ngầm sâu dưới đất. Người Pháp bèn xây một tháp nước ở vòng xoay này, dùng máy hơi nước để bơm. Về ngày hoàn thành, các nguồn không khớp nhau: ông Doling ghi đầu năm 1882, còn Wikipedia ghi năm 1878. Theo trang Saigoneer, dưới lòng đất còn có một hầm lọc dài một trăm hai mươi mét, nằm ngay bên dưới hồ bây giờ. Rồi thành phố đông lên, tháp không đủ nước cho mọi người. Đầu những năm 1920, khi có nhà máy nước mới, tháp bị dỡ bỏ.",
                "Where the whole city got its water",
                "Before there was a lake, this was where Saigon got its drinking water. According to the historian Tim Doling, workers digging the foundations of Notre-Dame Cathedral in 1877 struck water deep underground. So the French built a water tower at this roundabout, with a steam engine to pump. The sources do not agree on when it was finished: Doling says early 1882, Wikipedia says 1878. According to Saigoneer there was also a filtering chamber below ground, one hundred and twenty metres long, right under today's lake. Then the city grew, and the tower could no longer supply everyone. In the early 1920s, when a new waterworks was ready, it was taken down.",
                Page("Historic Vietnam (Tim Doling)", "Saigon Waterworks tower", "https://historicvietnam.com/saigon-waterworks-tower"),
                saigoneer, Wikipedia("Turtle Lake (Ho Chi Minh City)", "Turtle_Lake_(Ho_Chi_Minh_City)"))
        ];
    }

    private static PoiStory[] TanDinhChurch()
    {
        const string poi = "2d1b290b-5f20-5847-a970-45b071046a5d";
        var doling = Page("Historic Vietnam (Tim Doling)", "Tan Dinh Church", "https://historicvietnam.com/tan-dinh-church");
        var saigoneer = Page("Saigoneer", "How Nhà Thờ Tân Định, Saigon's Iconic Pink Church, Came to Be", "https://saigoneer.com/saigon-heritage/2488-old-saigon-building-of-the-week-tan-d-nh-church");
        return
        [
            Story("a22a03b6-d13b-5254-857c-016a3da2a049", poi, 1,
                "Nhà thờ xây bằng vé số",
                "Đây là nhà thờ Tân Định, nhà thờ màu hồng của Sài Gòn. Nhà thờ đầu tiên ở đây khánh thành tháng 12 năm 1876. Khoảng hai mươi năm sau, linh mục Louvet muốn xây lại cho lớn hơn mà không đủ tiền, nên ông mở xổ số để gây quỹ. Phần lớn nhà thờ bạn đang thấy có từ đợt xây ấy, trong những năm 1896 đến 1898. Tháp chuông tám cạnh cao hơn năm mươi hai mét thì đến năm 1929 mới có. Còn màu hồng nổi tiếng lại là phần trẻ nhất: nhà thờ chỉ được sơn hồng từ năm 1957.",
                "The church built by a lottery",
                "This is Tan Dinh Church, the pink church of Saigon. The first church here opened in December 1876. About twenty years later Father Louvet wanted to rebuild it on a larger scale but did not have the money, so he ran a lottery. Most of the church you see dates from that work, between 1896 and 1898. The eight-sided bell tower, more than fifty-two metres high, came only in 1929. The famous colour is the youngest part of all: the church has been pink only since 1957.",
                doling, saigoneer),
            Story("4596e510-b988-5a7d-8f58-30dca57ce23c", poi, 2,
                "Bàn thờ của đôi vợ chồng và cuốn từ điển",
                "Nếu vào trong, hãy nhìn bàn thờ chính bằng cẩm thạch Ý. Đó là quà của một đôi vợ chồng trong giáo xứ: ông François Haasz, người Pháp, và bà Anne Tống Thị Mực, người Việt. Bên cạnh nhà thờ từng có một nhà in. Người điều hành, linh mục Génibrel, bỏ ra mười bốn năm để làm cuốn từ điển Việt - Pháp, in năm 1898. Nhà in hoạt động đến năm 1951. Còn vị linh mục cho xây tháp chuông, cha Nguyễn Bá Tòng, về sau trở thành giám mục người Việt đầu tiên.",
                "A couple's altar and a dictionary",
                "If you go inside, look at the main altar of Italian marble. It was a gift from a couple in the parish: François Haasz, who was French, and Anne Tong Thi Muc, who was Vietnamese. Beside the church there was once a printing house. Father Génibrel, who ran it, spent fourteen years on a Vietnamese and French dictionary, printed in 1898. The press worked until 1951. The priest who had the bell tower built, Father Nguyen Ba Tong, later became the first Vietnamese bishop.",
                saigoneer, doling)
        ];
    }

    private static PoiStory[] HuyenSyChurch()
    {
        const string poi = "3a8003f7-ba71-5fdb-87f8-72583d1a0080";
        var doling = Page("Historic Vietnam (Tim Doling)", "Saigon's Favourite Churches: Huyện Sỹ Church", "https://www.historicvietnam.com/huyen-sy-church/");
        return
        [
            Story("b2a0148e-348f-58e4-86d7-47be9bd83a2c", poi, 1,
                "Một phần bảy gia tài",
                "Đây là nhà thờ Huyện Sỹ. Phần lớn nhà thờ mang tên một vị thánh, còn nhà thờ này được gọi theo tên người trả tiền. Ông Huyện Sỹ, một đại điền chủ, hiến đất và một phần bảy gia tài để xây. Công trình làm từ năm 1902 đến 1905, theo thiết kế của linh mục Boutier, có tháp chuông cao năm mươi bảy mét và cột đá hoa cương Biên Hòa. Nhưng ông không kịp nhìn thấy nó: ông mất năm 1900. Hiện ông nằm ở đây, trong gian nguyện phía sau bàn thờ, bên cạnh vợ. Trên hai ngôi mộ cẩm thạch là tượng nằm của hai người.",
                "One seventh of a fortune",
                "This is Huyen Sy Church. Most churches are known by the name of a saint; this one is known by the name of the man who paid for it. Huyen Sy, a great landowner, gave the land and one seventh of his family's fortune. The church was built from 1902 to 1905 to a design by Father Boutier, with a bell tower fifty-seven metres high and pillars of Bien Hoa granite. But he never saw it: he died in 1900. He lies here now, in the chapel behind the altar, beside his wife. On their two marble tombs lie statues of them both.",
                doling)
        ];
    }

    private static PoiStory[] WarRemnants()
    {
        const string poi = "bf3b357d-ae29-583a-a46e-225bb863b27d";
        var wikipedia = Wikipedia("War Remnants Museum", "War_Remnants_Museum");
        return
        [
            Story("e3903a5c-7814-585c-b959-53d02c9d9a77", poi, 1,
                "Bảo tàng ba lần đổi tên",
                "Đây là Bảo tàng Chứng tích Chiến tranh. Nơi này mở cửa ngày 4 tháng 9 năm 1975, chỉ bốn tháng sau khi chiến tranh kết thúc, trong tòa nhà cũ của Cơ quan Thông tin Mỹ. Tên của nó kể lại cả một giai đoạn. Ban đầu là Nhà trưng bày tội ác Mỹ - Ngụy. Năm 1990, chữ Mỹ và chữ Ngụy được bỏ đi. Năm 1995, khi Việt Nam và Mỹ bình thường hóa quan hệ, nơi này mang tên như bây giờ. Bên trong có những hình ảnh rất nặng nề, nên hãy cân nhắc nếu bạn đi cùng trẻ nhỏ.",
                "The museum that changed its name",
                "This is the War Remnants Museum. It opened on the fourth of September 1975, only four months after the war ended, in the former building of the United States Information Agency. Its names tell the story of an era. At first it was the Exhibition House for US and Puppet Crimes. In 1990 the words US and Puppet were dropped. In 1995, when Vietnam and the United States restored relations, it took the name it has today. Some of the pictures inside are very hard to look at, so think twice if you are with small children.",
                wikipedia),
            Story("f2b71352-5cb2-53d4-a7cd-ab38bd298445", poi, 2,
                "Những chiếc máy bay sơn lại",
                "Trong sân có một chiếc trực thăng Huey, một máy bay F-5A, một xe tăng M48 và nhiều vũ khí khác. Hãy nhìn kỹ dòng chữ Không quân Mỹ trên thân máy bay. Theo Wikipedia, nhiều chiếc thật ra từng thuộc Không quân Việt Nam Cộng hòa, và được sơn lại để trưng bày. Trong bảo tàng còn có một chiếc máy chém, được dùng lần cuối năm 1960. Và có những bức ảnh của Bunyo Ishikawa, phóng viên ảnh người Nhật, người đã tặng tác phẩm của mình cho bảo tàng năm 1998.",
                "The repainted aircraft",
                "In the yard stand a Huey helicopter, an F-5A fighter, an M48 tank and many other weapons. Look closely at the words US Air Force on the aircraft. According to Wikipedia, many of them in fact belonged to the South Vietnamese Air Force and were repainted for display. The museum also has a guillotine that was last used in 1960. And there are photographs by Bunyo Ishikawa, a Japanese photojournalist who gave his work to the museum in 1998.",
                wikipedia)
        ];
    }

    private static PoiStory[] JadeEmperorPagoda()
    {
        const string poi = "22d6e1db-38c1-5f3e-9541-1cdf679c0556";
        var tourism = Page("vietnamtourism.com", "Chùa Ngọc Hoàng ở TP.HCM: lịch sử, các điện thờ và hướng dẫn", "https://www.vietnamtourism.com/vi/chua-ngoc-hoang-o-tp-hcm-lich-su-cac-dien-tho-va-huong-dan");
        return
        [
            Story("103d50ae-40e3-5e34-a1c6-db9f657819fb", poi, 1,
                "Ngôi chùa của Ngọc Hoàng",
                "Đây là chùa Ngọc Hoàng. Gọi là chùa, nhưng ngồi ở chính điện không phải Đức Phật mà là Ngọc Hoàng, vị vua của trời. Người lập ra nơi này là Lưu Minh, một thương nhân gốc Quảng Đông. Xây năm nào thì các tài liệu không thống nhất, có chỗ ghi 1892, có chỗ ghi 1909. Ban đầu đây là Ngọc Hoàng Điện, đến năm 1984 mới có tên chùa Phước Hải. Trong sân có hồ thả rùa, nên nhiều người quen gọi là chùa Rùa. Tháng 5 năm 2016, Tổng thống Mỹ Barack Obama đã ghé thăm nơi này.",
                "The temple of the Jade Emperor",
                "This is the Jade Emperor Pagoda. It is called a pagoda, but the figure in the main hall is not the Buddha. It is the Jade Emperor, the ruler of heaven. The founder was Luu Minh, a merchant from Guangdong. The sources do not agree about when it was built: some say 1892, others 1909. At first it was the Hall of the Jade Emperor, and only in 1984 did it receive the Buddhist name Phuoc Hai. There is a turtle pond in the yard, so many people call it the Turtle Pagoda. In May 2016 the American president Barack Obama visited.",
                tourism, Wikipedia("Jade Emperor Pagoda", "Jade_Emperor_Pagoda")),
            Story("a0a16f1f-cd70-5432-b431-b7fb20b8aa0a", poi, 2,
                "Mười hai bà mụ và ông tơ bà nguyệt",
                "Bên trong có khoảng ba trăm pho tượng, một số làm bằng giấy bồi. Hãy tìm gian thờ Kim Hoa Thánh Mẫu cùng mười hai bà mụ, nơi nhiều người đến cầu con. Gần đó là ông Tơ bà Nguyệt, hai vị se duyên. Có một gian khác kể chuyện ngược lại: những tấm gỗ chạm mười điện Diêm Vương, nơi người chết bị phán xét. Đi hết một vòng, bạn gặp đủ từ lúc chào đời, lấy vợ lấy chồng, cho đến sau khi chết. Ngôi chùa được công nhận là di tích quốc gia năm 1994.",
                "Twelve midwives and two matchmakers",
                "Inside are about three hundred statues, some of them made of papier-mâché. Look for the hall of Kim Hoa and the twelve midwives, where many people come to pray for a child. Nearby are the two matchmakers who tie couples together. Another hall tells the opposite story: carved wooden panels of the ten courts of hell, where the dead are judged. Walk all the way round and you will have met birth, marriage, and what comes after death. The temple has been a national monument since 1994.",
                tourism)
        ];
    }

    private static PoiStory[] ThienHauTemple()
    {
        const string poi = "e85cdd6b-d177-5ad7-9702-0cb2ad31633b";
        var wikipedia = Wikipedia("Thien Hau Temple (Cholon)", "Thien_Hau_Temple_(Cholon)");
        return
        [
            Story("d4f0278e-9be4-5327-a522-71dc1f81eb4e", poi, 1,
                "Nữ thần của người đi biển",
                "Đây là chùa Bà Thiên Hậu, trong Chợ Lớn. Bà Thiên Hậu là nữ thần che chở cho người đi biển. Cộng đồng người Quảng Đông dựng ngôi miếu này vào khoảng năm 1760. Hãy ngước nhìn mái: ở đó có cả một thành phố thu nhỏ bằng gốm, kể các tích trong tín ngưỡng và truyền thuyết Trung Hoa. Trong sân còn có cảnh phố thị thế kỷ mười chín, với diễn viên, yêu quái, thú vật, và cả những thủy thủ, thương nhân phương Tây. Bạn thử tìm một ông Tây trên đó xem.",
                "The goddess of people at sea",
                "This is the Thien Hau Temple in Cholon. Thien Hau is the goddess who protects people at sea. The Cantonese community built this temple around the year 1760. Look up at the roof: there is a whole miniature city in porcelain, telling stories from Chinese religion and legend. In the courtyard are scenes of a nineteenth-century town, with actors, demons, animals, and even European sailors and traders. See if you can find one of the foreigners.",
                wikipedia),
            Story("86a7b72f-c07b-526e-accd-9f7729b61ed2", poi, 2,
                "Quả chuông biết ơn",
                "Trong miếu có một quả chuông đồng lớn, đúc năm 1830. Người ta đánh chuông khi có ai cúng dường một khoản lớn. Trên bàn thờ là ba pho tượng Bà. Mỗi năm, vào ngày 23 tháng 3 âm lịch, ngày vía Bà, pho tượng chính được rước khỏi bàn thờ và đi qua các con phố Chợ Lớn. Hơn hai trăm năm qua, ngôi miếu được sửa nhiều lần, vào những năm 1800, 1842, 1882, 1890 và 1916, nhưng vẫn ở nguyên chỗ này.",
                "The bell that says thank you",
                "The temple has a large bronze bell, cast in 1830. It is rung when someone makes a large donation. On the altar are three statues of the goddess. Every year, on the twenty-third day of the third lunar month, her birthday, the main statue is taken from the altar and carried through the streets of Cholon. In more than two hundred years the temple has been repaired many times, in 1800, 1842, 1882, 1890 and 1916, but it has stayed in this place.",
                wikipedia)
        ];
    }

    private static PoiStory[] MeLinhSquare()
    {
        const string poi = "269136a0-1a33-5c6d-97ba-d62f633d8e63";
        return
        [
            Story("837afed7-5f2e-59ad-8f18-bd1326987e40", poi, 1,
                "Ba bức tượng trên một chỗ đứng",
                "Đây là công trường Mê Linh, nơi tượng Trần Hưng Đạo nhìn ra sông Sài Gòn. Trước ông, chỗ này đã có hai bức tượng khác, và cả hai đều bị kéo đổ. Đầu tiên là đô đốc Pháp Rigault de Genouilly, dựng năm 1879, bị lấy đi sau Cách mạng tháng Tám năm 1945. Tháng 3 năm 1962, bà Ngô Đình Nhu cho dựng tượng Hai Bà Trưng. Chỉ hơn một năm sau, khi chính quyền ông Diệm sụp đổ, đám đông kéo tượng xuống và lăn chiếc đầu tượng qua các con phố. Chiếc bệ bỏ trống đến năm 1967, khi hải quân dựng tượng Trần Hưng Đạo.",
                "Three statues in one spot",
                "This is Me Linh Square, where the statue of Tran Hung Dao looks out over the Saigon River. Two other statues stood here before him, and both were taken down. The first was the French admiral Rigault de Genouilly, put up in 1879 and removed after the August Revolution of 1945. In March 1962 Madame Nhu had a statue of the Trung Sisters erected. Little more than a year later, when President Diem's government fell, a crowd pulled it down and rolled its head through the streets. The pedestal stood empty until 1967, when the navy put up Tran Hung Dao.",
                Wikipedia("Mê Linh Square", "M%C3%AA_Linh_Square"))
        ];
    }

    private static PoiStory[] ContinentalHotel()
    {
        const string poi = "3933356b-12be-5f20-81bc-773dd38408f1";
        var wikipedia = Wikipedia("Hotel Continental Saigon", "Hotel_Continental_Saigon");
        return
        [
            Story("6efb44fa-4d1e-5480-9c41-514fb9731ef9", poi, 1,
                "Khách sạn biết hết mọi tin tức",
                "Đây là khách sạn Continental, mở cửa từ năm 1880. Thời chiến tranh chống Pháp, nơi này có biệt danh Đài Catinat, theo tên con đường trước cửa, vì phóng viên, chính khách và giới làm ăn đều tụ về đây trao đổi tin tức. Nhà văn Graham Greene ở dài ngày tại phòng 214, và khách sạn xuất hiện trong cuốn tiểu thuyết Người Mỹ trầm lặng của ông. Đến thời chiến tranh với Mỹ, hai tờ báo Time và Newsweek đặt văn phòng ngay trên tầng hai. Có điều thú vị: khi quay bộ phim năm 2002, đoàn phim lại dùng khách sạn Caravelle để đóng thế nơi này.",
                "The hotel that heard all the news",
                "This is the Hotel Continental, open since 1880. During the war against the French it was nicknamed Radio Catinat, after the street outside, because reporters, politicians and business people all came here to trade news. The writer Graham Greene stayed for a long time in room 214, and the hotel appears in his novel The Quiet American. During the American war both Time and Newsweek had their offices on the second floor. One curious detail: when the film was made in 2002, the Caravelle Hotel stood in for this one.",
                wikipedia),
            Story("08ffdb8c-6b2d-5953-8a8d-a1deaf7b06d4", poi, 2,
                "Ông công tước, người đảo Corse và phòng 37",
                "Khách sạn này đổi chủ nhiều lần, và mỗi người chủ là một câu chuyện. Người xây nó, ông Pierre Cazeau, vốn làm đồ gia dụng và vật liệu xây dựng. Năm 1878, ông bắt đầu dựng khách sạn, để người Pháp vừa qua chuyến tàu biển dài có chỗ nghỉ sang trọng như ở quê nhà. Năm 1911, khách sạn được bán cho một công tước, ông Montpensier. Đến năm 1930, chủ mới là Mathieu Franchini, người đảo Corse, bị đồn là dân giang hồ. Sau ông, con trai ông là Philippe nối nghiệp. Rồi năm 1975, trong những ngày cuối của chiến tranh, nhà báo Mỹ Hunter Thompson ở phòng 37 để viết về Sài Gòn.",
                "A duke, a Corsican and room 37",
                "This hotel has changed hands many times, and every owner is a story. The man who built it, Pierre Cazeau, made household goods and building materials. In 1878 he began the hotel, so that French travellers could rest in the style of home after a long sea voyage. In 1911 it was sold to a duke, Montpensier. In 1930 the new owner was Mathieu Franchini, a Corsican who was rumoured to be a gangster. His son Philippe ran the hotel after him. Then, in the last days of the war in 1975, the American journalist Hunter Thompson stayed in room 37 to write about Saigon.",
                wikipedia,
                Page("Famous Hotels", "Continental Saigon", "https://famoushotels.org/hotels/continental-saigon"))
        ];
    }

    private static PoiStory[] BookStreet()
    {
        const string poi = "5fd2bfe0-7ebb-584a-a93f-51f99711cfef";
        return
        [
            Story("41a74a55-280a-5994-a831-6543dffdb01d", poi, 1,
                "Con đường chỉ bán sách",
                "Đây là Đường Sách, trên đường Nguyễn Văn Bình, ngay cạnh Bưu điện. Con đường ngắn này thành đường sách từ ngày 9 tháng 1 năm 2016. Lúc mở cửa chỉ có mười chín gian hàng của mười bốn nhà xuất bản và công ty sách. Mười năm sau, theo báo Tuổi Trẻ, ở đây có ba mươi gian hàng của hơn hai mươi đơn vị. Mỗi ngày có khoảng ba nghìn lượt khách, gần một phần ba là người nước ngoài. Nếu đi mỏi chân, đây là chỗ hợp để ngồi xuống với một cuốn sách.",
                "The street that sells only books",
                "This is Book Street, on Nguyen Van Binh Street, right beside the Post Office. This short street became a book street on the ninth of January 2016. It opened with only nineteen stalls. Ten years later, according to the newspaper Tuoi Tre, it has thirty, run by more than twenty publishers and book companies. About three thousand people come every day, and almost a third of them are from abroad. If your feet are tired, this is a good place to sit down with a book.",
                Page("Tuổi Trẻ", "10 năm hoạt động, Đường sách TP.HCM thu trên 433 tỉ đồng", "https://tuoitre.vn/10-nam-hoat-dong-duong-sach-tp-hcm-thu-tren-433-ti-dong-20260108141811215.htm"))
        ];
    }

    private static PoiStory[] Zoo()
    {
        const string poi = "8c48941c-5dd9-55ab-a896-62de678c4967";
        var wikipedia = Wikipedia("Saigon Zoo and Botanical Gardens", "Saigon_Zoo_and_Botanical_Gardens");
        return
        [
            Story("e73bc848-7eea-5d83-9224-2f35c6bef3f1", poi, 1,
                "Một trong những sở thú lâu đời nhất thế giới",
                "Đây là Thảo Cầm Viên, người Sài Gòn gọi là Sở Thú. Nơi này được lập năm 1864, theo lệnh đô đốc Pháp de La Grandière, và mở cửa cho công chúng ngày 17 tháng 2 năm 1869. Từ đó đến nay, sở thú chưa từng ngừng hoạt động. Người gây dựng vườn cây là nhà thực vật học Louis Pierre, làm giám đốc đến năm 1877. Trong khuôn viên có đền thờ vua Hùng, nhưng ban đầu tòa nhà ấy được dựng để tưởng nhớ những người lính Đông Dương chết cho nước Pháp trong Thế chiến thứ nhất.",
                "One of the oldest zoos in the world",
                "This is the Saigon Zoo and Botanical Gardens. The French admiral de La Grandière ordered it in 1864, and it opened to the public on the seventeenth of February 1869. It is one of the oldest zoos in the world that has never stopped operating. The botanist Louis Pierre created the gardens and directed them until 1877. In the grounds stands a temple to the Hung Kings, but it was first built as a memorial to soldiers from Indochina who died for France in the First World War.",
                wikipedia)
        ];
    }

    private static PoiStory[] MariammanTemple()
    {
        const string poi = "64a399fa-f9e3-595e-93df-4779068cba44";
        return
        [
            Story("bdb63e8d-cb88-5d52-a65a-993e2f06369f", poi, 1,
                "Ngôi đền của năm mươi gia đình",
                "Đây là đền Mariamman, một ngôi đền Ấn Độ giáo gần chợ Bến Thành. Đền do những thương nhân từ Tamil Nadu, miền Nam Ấn Độ, dựng vào cuối thế kỷ mười chín để thờ nữ thần Mariamman. Hãy nhìn ngọn tháp trên cổng: nó cao khoảng mười hai mét và phủ kín tượng thần. Ngày nay chỉ còn khoảng năm mươi gia đình người Tamil trong thành phố đến đây. Nhưng ngôi đền không vắng, vì phần lớn người đến khấn là người Việt và người Hoa, những người tin vào sự linh thiêng của nữ thần.",
                "The temple of fifty families",
                "This is the Mariamman Temple, a Hindu temple near Ben Thanh Market. Traders from Tamil Nadu in southern India built it in the late nineteenth century for the goddess Mariamman. Look at the tower above the gate: it is about twelve metres high and covered with statues of gods. Only about fifty Tamil families in the city come here now. But the temple is not empty, because most of the people who pray here are Vietnamese and Chinese, who believe in the power of the goddess.",
                Page("Sài Gòn Giải Phóng", "Saigon's most popular Hindu temple", "https://en.sggp.org.vn/saigons-most-popular-hindu-temple-post81021.html"),
                Wikipedia("Mariamman Temple, Ho Chi Minh City", "Mariamman_Temple,_Ho_Chi_Minh_City"))
        ];
    }

    private static PoiStory[] BinhTayMarket()
    {
        const string poi = "c854d2ce-2a97-5ffb-a97b-26c6c3fba913";
        return
        [
            Story("40d48119-37db-5855-b761-d7b2ba8cdd3d", poi, 1,
                "Người xây chợ không kịp thấy chợ mở cửa",
                "Đây là chợ Bình Tây, ngôi chợ lớn nhất Chợ Lớn. Người góp đất và tiền để xây là Quách Đàm, một thương nhân sinh năm 1863 ở vùng Triều Châu. Ông bắt đầu bằng nghề mua bán chai lọ cũ, rồi chuyển sang da trâu, bong bóng cá, và dần thành người giàu có. Năm 1925, ông tặng thành phố khu đất này. Chợ xây được nửa chừng thì ông mất, tháng 5 năm 1927. Đến ngày 28 tháng 9 năm 1928, chợ mới khánh thành. Tượng đồng của ông từng đứng giữa sân chợ, nay nằm ở Bảo tàng Mỹ thuật. Trước đài nước trong chợ bây giờ là một bức tượng bán thân.",
                "The man who never saw his market open",
                "This is Binh Tay Market, the largest market in Cholon. The man who gave the land and helped to pay for it was Quach Dam, a merchant born in 1863 in the Chaozhou region of China. He began by buying and selling old bottles, moved on to buffalo hides and fish bladders, and slowly grew rich. In 1925 he gave this land to the city. He died in May 1927, when the market was only half built. It opened on the twenty-eighth of September 1928. His bronze statue once stood in the middle of the courtyard and is now at the Museum of Fine Arts. A bust stands in front of the market fountain today.",
                Page("Historic Vietnam (Tim Doling)", "Quach Dam: Cho Lon's King of Commerce", "https://www.historicvietnam.com/quach-dam/"),
                Wikipedia("Bình Tây Market", "B%C3%ACnh_T%C3%A2y_Market"))
        ];
    }
}
