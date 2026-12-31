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
                wikipedia),
            Story("fcebcc02-a4fc-5ea2-a652-faff822898bf", poi, 3,
                "Quán cà phê để nghe chim",
                "Sáng sớm ở Tao Đàn từng có một quán cà phê đặc biệt. Khách mang theo lồng chim. Họ treo lồng lên những cái móc dưới tán cây, gọi ly cà phê, rồi ngồi nghe chim của mình hót cùng chim của người khác. Có sơn ca, hoàng yến, chích bông. Buổi họp chợ tiếng hót này bắt đầu từ khoảng sáu giờ, và đến giữa buổi sáng thì tan. Theo Wikipedia, khi khu đất trong công viên được dùng để làm ga metro, quán đã dời sang bên kia đường. Còn nếu bạn đến vào dịp trước Tết, công viên có Hội Hoa Xuân, tổ chức mỗi năm.",
                "The café for listening to birds",
                "Early mornings in Tao Dan Park used to have a special café. The guests brought birdcages. They hung them on hooks under the trees, ordered coffee, and sat listening to their own birds sing along with everyone else's. There were larks, canaries and tailorbirds. The gathering began at about six and was over by the middle of the morning. According to Wikipedia, when that part of the park became a building site for a metro station, the café moved across the street. And if you come shortly before the Lunar New Year, the park holds its spring flower festival, as it does every year.",
                Wikipedia("Tao Đàn Park", "Tao_%C4%90%C3%A0n_Park", SecondRound),
                Page("vietnamtourism.com", "Công viên Tao Đàn, TP.HCM: lịch sử, quán cà phê chim cảnh, đền Hùng Vương và cẩm nang tham quan",
                    "https://www.vietnamtourism.com/vi/cong-vien-tao-dan-tp-hcm-lich-su-quan-ca-phe-chim-canh", SecondRound))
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
                Page("VietNamNet", "The perfect mummy of a female Vietnamese aristocrat", "https://vietnamnet.vn/en/the-perfect-mummy-of-a-female-vietnamese-aristocrat-E166343.html")),
            Story("1dc76a0f-7617-51a3-bf3e-06e9d230fc82", poi, 3,
                "Pho tượng Phật tạc từ một thân cây",
                "Giữa năm 1937, người dân ấp Lợi Mỹ, ở vùng Sa Đéc cũ, tìm thấy một pho tượng Phật bằng gỗ. Tượng cao hai mét, nặng hơn một trăm ký, và được tạc từ đúng một thân cây trai. Nhà khảo cổ Louis Malleret cho rằng tượng mang nét điêu khắc của văn hóa Óc Eo, cách nay khoảng một nghìn năm trăm năm. Tượng được đưa về chính bảo tàng này, khi ấy còn mang tên Blanchard de la Brosse. Vùng đồng bằng còn cho thấy những pho tượng gỗ khác. Năm 1943, ở Đồng Tháp, người ta tìm thấy một pho bằng gỗ sao, cao gần hai mét bảy. Năm 1947, ở Long An, lại có một pho nhỏ hơn, bằng gỗ bằng lăng.",
                "A Buddha carved from a single tree",
                "In the middle of 1937 people in the hamlet of Loi My, in the old Sa Dec area, found a wooden Buddha. It is two metres high, weighs more than a hundred kilos, and was carved from the trunk of a single tree. The archaeologist Louis Malleret saw in it the sculpture of the Oc Eo culture, about fifteen hundred years ago. It was brought to this very museum, then still named after Blanchard de la Brosse. The delta has given up other wooden Buddhas too. In 1943 one almost two metres seventy high was found in Dong Thap, and in 1947 a smaller one was found in Long An.",
                Page("Pháp luật Việt Nam", "Tượng gỗ Phật Thích Ca Mâu Ni 1.500 tuổi tiêu biểu cho nghệ thuật điêu khắc của nền văn hóa Óc Eo",
                    "https://baophapluat.vn/tuong-go-phat-thich-ca-mau-ni-1500-tuoi-tieu-bieu-cho-nghe-thuat-dieu-khac-cua-nen-van-hoa-oc-eo-post378097.html", SecondRound),
                Page("VnExpress", "Những bảo vật quốc gia",
                    "https://vnexpress.net/nhung-bao-vat-quoc-gia-3979922.html", SecondRound))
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
                Wikipedia("Dragon House (Ho Chi Minh City)", "Dragon_House_(Ho_Chi_Minh_City)"), znews, vtc),
            Story("c84f0a69-6e9f-53f1-9f22-d69b85db8329", poi, 3,
                "Bến cảng qua nhiều người thuê",
                "Bến cảng này mở cửa đón tàu quốc tế từ những năm 1860, và người ra vào thay đổi theo từng thời. Đầu tiên là hãng tàu Pháp Messageries, bên đã xây bến cảng từ năm 1862. Năm 1914, cảng được công nhận là cảng công lập. Đến thời chiến tranh với Mỹ, tòa nhà có hai con rồng này được cơ quan vận tải biển của quân đội Mỹ sử dụng. Rồi năm 1979, nơi đây thành khu lưu niệm về một người từng rời bến trên một chuyến tàu Pháp. Cũng một mái nhà rồng ấy, nhưng mỗi thời người ta nhìn nó một cách khác.",
                "One wharf, many tenants",
                "This port has received ships from abroad since the 1860s, and the people coming and going changed with the times. First came the French shipping line Messageries, which had begun building the port in 1862. In 1914 the port was made a public one. During the American war the house with the two dragons was used by the sea transport service of the United States military. Then in 1979 it became a memorial to a man who had once left this wharf on a French ship. It is the same dragon roof, but each era has looked at it in a different way.",
                Wikipedia("Dragon House (Ho Chi Minh City)", "Dragon_House_(Ho_Chi_Minh_City)", SecondRound),
                Page("Nhân Dân", "Thương cảng đầu tiên ở Việt Nam",
                    "https://nhandan.vn/post-565755.html", SecondRound))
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
                Wikipedia("Mong Bridge", "Mong_Bridge")),
            Story("6c2b3792-2120-5320-bc81-1285fbfe5618", poi, 2,
                "Cây cầu có hai ngày sinh",
                "Cầu Mống bao nhiêu tuổi? Còn tùy bạn hỏi ai. Một số báo và trang du lịch trong nước ghi cầu được xây năm 1893, và có trang nói do công ty Levallois Perret làm. Nhà nghiên cứu Tim Doling thì ghi năm 1881 và 1882, do hãng Eiffel làm. Ông còn cho biết một chi tiết giúp gỡ rối: Levallois Perret chính là cái tên mới của hãng Eiffel, đổi sau năm 1893. Như vậy, về người xây, có thể cả hai bên đều nói về cùng một công ty. Còn năm sinh của cây cầu thì đến nay các nguồn vẫn chưa thống nhất.",
                "The bridge with two birthdays",
                "How old is Mong Bridge? It depends on whom you ask. Some Vietnamese newspapers and travel pages say it was built in 1893, and one names a company called Levallois Perret. The historian Tim Doling gives 1881 and 1882, and the company of Eiffel. He also offers a detail that helps: Levallois Perret was simply the new name of Eiffel's company, taken after 1893. So when it comes to the builder, both sides may be talking about the same firm. As for the year, the sources still do not agree.",
                Page("Znews", "Cầu cổ 125 tuổi với kiến trúc Pháp ở Sài Gòn chi chít vết nứt lớn",
                    "https://znews.vn/cau-co-125-tuoi-voi-kien-truc-phap-o-sai-gon-chi-chit-vet-nut-lon-post779161.html", SecondRound),
                Page("VinWonders", "Cầu Mống - điểm hò hẹn, check in được giới trẻ săn đón",
                    "https://vinwonders.com/vi/wonderpedia/news/cau-mong-sai-gon/", SecondRound),
                Page("Historic Vietnam (Tim Doling)", "The rainbow bridge: a true Eiffel classic",
                    "https://www.historicvietnam.com/the-rainbow-bridge-a-true-eiffel-classic/", SecondRound)),
            Story("f92a6801-11ad-5b94-b99a-3ba9998564b6", poi, 3,
                "Những ổ khóa trên lan can",
                "Cầu Mống được xây để đi làm: nó nối khu trung tâm với trụ sở hãng tàu bên Khánh Hội, và xe cộ từng chạy qua đây. Bây giờ cầu chỉ còn dành cho người đi bộ, và có thêm một cái tên khác: cầu Tình Yêu. Các đôi trẻ đến đây hẹn hò, móc ổ khóa lên lan can để hẹn ước. Năm 2012, cầu được lắp đèn, nên buổi tối cả nhịp cầu sáng đèn. Cầu Mống từng có một người chị em gần như giống hệt ở Chợ Lớn, tên là cầu Malabars, nhưng cây cầu ấy đã bị phá từ những năm 1930.",
                "The padlocks on the railing",
                "Mong Bridge was built for work: it joined the town centre to the offices of a shipping line in Khanh Hoi, and vehicles used to cross it. Now it belongs to people on foot, and it has another name: the Bridge of Love. Young couples meet here and hang padlocks on the railing as a promise. Lights were installed in 2012, so the whole arch is lit in the evening. Mong Bridge once had a sister in Cholon that looked almost the same, the Pont des Malabars, but that one was demolished in the 1930s.",
                Page("Znews", "Cầu cổ 125 tuổi với kiến trúc Pháp ở Sài Gòn chi chít vết nứt lớn",
                    "https://znews.vn/cau-co-125-tuoi-voi-kien-truc-phap-o-sai-gon-chi-chit-vet-nut-lon-post779161.html", SecondRound),
                Page("Historic Vietnam (Tim Doling)", "The rainbow bridge: a true Eiffel classic",
                    "https://www.historicvietnam.com/the-rainbow-bridge-a-true-eiffel-classic/", SecondRound))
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
                saigoneer, doling),
            Story("e8344cf8-0b2b-56eb-b1d0-0776b5c6dbbc", poi, 3,
                "Những đứa trẻ bên nhà thờ",
                "Bên cạnh nhà thờ từng có một nơi đầy trẻ em. Linh mục Éveillard, người trông coi việc xây nhà thờ đầu tiên, mời các nữ tu dòng Thánh Phaolô đến mở trại mồ côi và trường nội trú ở đây, từ năm 1877. Chỉ vài năm sau, nơi đây có khoảng ba trăm trẻ. Ông còn lập nhà in để dạy nghề cho những em nghèo. Về sau có thêm trường cho trẻ câm điếc. Ông mất năm 1883 và được chôn dưới nền nhà thờ, nay vẫn còn thấy bia mộ. Phần lớn khu trường cũ bây giờ là trường trung học Hai Bà Trưng.",
                "The children beside the church",
                "Beside the church there was once a place full of children. Father Éveillard, who oversaw the first church, invited the Sisters of Saint Paul to open an orphanage and boarding school here, from 1877. Within a few years it had about three hundred children. He also set up a printing house, to teach a trade to children from poor families. Later there was a school for deaf and mute children too. He died in 1883 and was buried beneath the church, where his tombstone can still be seen. Most of the old school is now Hai Ba Trung High School.",
                Page("Historic Vietnam (Tim Doling)", "Saigon's Favourite Churches – Tan Dinh Church",
                    "https://historicvietnam.com/tan-dinh-church", SecondRound))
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
                doling),
            Story("0fb99929-7940-56d9-aad5-618d756a54a0", poi, 2,
                "Nhất Sỹ, nhì Phương",
                "Người Sài Gòn xưa có câu nói về bốn người giàu nhất miền Nam: nhất Sỹ, nhì Phương, tam Xường, tứ Hỏa. Người đứng đầu, ông Sỹ, chính là người xây nhà thờ này. Tên thật của ông là Lê Phát Đạt. Ông sinh ở Cầu Kho trong một gia đình Công giáo gốc Tân An, từng đi học để làm linh mục ở Penang, rồi về làm thông ngôn. Năm 1880, ông vào Hội đồng Quản hạt Nam Kỳ, và từ đó có được những khu đất làm nên gia tài. Còn một chi tiết nữa: cháu gái của ông, Nguyễn Hữu Thị Lan, về sau là Nam Phương Hoàng hậu, vợ vua Bảo Đại.",
                "First comes Sy",
                "Old Saigon had a saying about the four richest men in the south: first Sy, second Phuong, third Xuong, fourth Hoa. The man at the top, Sy, is the one who built this church. His real name was Le Phat Dat. He was born in Cau Kho to a Catholic family from Tan An, studied for the priesthood in Penang, and came home to work as an interpreter. In 1880 he joined the Colonial Council of Cochinchina, and there he acquired the land that made his fortune. One more detail: his granddaughter, Nguyen Huu Thi Lan, became Empress Nam Phuong, the wife of Bao Dai.",
                Page("Historic Vietnam (Tim Doling)", "Saigon's Favourite Churches – Huyện Sỹ Church",
                    "https://www.historicvietnam.com/huyen-sy-church/", SecondRound)),
            Story("9f3aacfa-5131-5969-b128-09e2e729f49c", poi, 3,
                "Người lái buôn được phong thánh",
                "Trước nhà thờ có tượng một người Việt: thánh Matthêu Lê Văn Gẫm. Ông là một thương nhân ở tỉnh Biên Hòa. Ông bị bắt rồi bị xử chém ngay ở vùng Chợ Đũi này. Năm 1900, Giáo hoàng Lêô mười ba phong chân phước cho ông. Năm ấy cũng là năm ông Huyện Sỹ qua đời, hai năm trước khi nhà thờ khởi công. Mỗi năm, vào ngày 11 tháng 5, nhà thờ vẫn làm lễ tưởng nhớ người lái buôn ấy. Trong tháp phía trên có bốn quả chuông đúc ở Pháp năm 1905. Hai quả lớn nhất là quà của con trai ông Huyện Sỹ và vợ.",
                "The merchant who was honoured",
                "In front of the church stands the statue of a Vietnamese man: Saint Matthew Le Van Gam. He was a merchant from Bien Hoa province. He was captured and beheaded here, in the Cho Dui area. In 1900 Pope Leo the Thirteenth beatified him. That was also the year Huyen Sy died, two years before work on the church began. Every year, on the eleventh of May, the church still holds a feast in memory of the merchant. In the tower above hang four bells cast in France in 1905. The two largest were a gift from Huyen Sy's son and his wife.",
                Page("Historic Vietnam (Tim Doling)", "Saigon's Favourite Churches – Huyện Sỹ Church",
                    "https://www.historicvietnam.com/huyen-sy-church/", SecondRound))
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
                wikipedia),
            Story("9dfdb7bb-95a3-56a9-9835-763e76280b03", poi, 3,
                "Những người chụp ảnh không trở về",
                "Trong bảo tàng có một phòng ảnh mang tên Requiem, nghĩa là khúc cầu hồn. Người chụp những tấm ảnh này đều đã chết hoặc mất tích khi đang làm việc. Có một trăm ba mươi lăm phóng viên ảnh như thế, từ mọi phía của cuộc chiến. Hai đồng nghiệp của họ, Horst Faas và Tim Page, tập hợp những tấm ảnh và làm thành sách năm 1997. Người dân và công ty ở bang Kentucky, Mỹ, góp tiền để đưa bộ ảnh sang Việt Nam. Năm 2000, triển lãm ở thành phố này dự định mở hai tuần, nhưng người xem đông đến mức kéo dài gần ba tháng.",
                "The photographers who did not come back",
                "In this museum there is a room of photographs called Requiem. The people who took these pictures all died or went missing at work. There were one hundred and thirty-five of them, from every side of the war. Two of their colleagues, Horst Faas and Tim Page, gathered the pictures and made them into a book in 1997. People and companies in the American state of Kentucky paid to bring the collection to Vietnam. In 2000 the exhibition in this city was planned for two weeks, but so many people came that it stayed open for almost three months.",
                Page("VVHP: Arts of War", "Requiem – The Vietnam Collection",
                    "https://vvhp.vietvet.org/artsofwar/reqdoc2.htm", SecondRound),
                Page("Rusty Compass", "War Remnants Museum, Saigon",
                    "https://rustycompass.com/gallery/war-remnants-museum-saigon-7", SecondRound),
                Wikipedia("Tim Page (photographer)", "Tim_Page_(photographer)", SecondRound))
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
                tourism),
            Story("1b2e5b61-9e91-5ab9-9132-00b4995c8dd0", poi, 3,
                "Người lập chùa và hội kín",
                "Vì sao một thương nhân lại bỏ tiền xây ngôi chùa lớn thế này? Theo học giả Vương Hồng Sển, ông Lưu Minh ăn chay trường, theo đạo Minh Sư, và nuôi chí lật đổ nhà Mãn Thanh bên Trung Quốc. Ông lập chùa vừa để thờ phượng, vừa để làm nơi hội kín. Nhà Thanh sụp đổ đã lâu, còn ngôi chùa thì vẫn đông. Nhiều người đến để xin con. Họ được cho một sợi chỉ đỏ: muốn con trai thì treo lên tượng bên phải, muốn con gái thì treo bên trái. Rồi họ xoa bụng bà mụ ba cái, và xoa bụng mình ba cái.",
                "The founder and the secret society",
                "Why would a merchant pay for a temple as large as this? According to the scholar Vuong Hong Sen, Luu Minh was a strict vegetarian who followed the Minh Su faith and was determined to overthrow the Qing dynasty in China. He founded the temple both as a place of worship and as a meeting place for a secret society. The Qing dynasty fell long ago, but the temple is still busy. Many people come to ask for a child. They are given a red thread: for a boy they hang it on a statue to the right, for a girl to the left. Then they rub the midwife's belly three times, and their own three times.",
                Page("Pháp luật Việt Nam", "Bí ẩn trong ngôi chùa cầu con nổi tiếng Sài thành",
                    "https://baophapluat.vn/bi-an-trong-ngoi-chua-cau-con-noi-tieng-sai-thanh-post219178.html", SecondRound))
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
                wikipedia),
            Story("7e538f34-d1e3-5681-8d6c-8285a9999760", poi, 3,
                "Cô gái được thăng chức",
                "Trước khi là nữ thần, Bà Thiên Hậu được tin là một cô gái có thật. Tên cô là Lâm Mặc Nương, sống ở Phúc Kiến, Trung Quốc, vào khoảng thế kỷ thứ mười. Truyền thuyết kể rằng trong một cơn bão, cô đã dùng năng lực tâm linh cứu người thân trong nhà. Sau khi cô mất, những người đi biển bắt đầu thờ cô. Rồi các triều đình lần lượt ban tước cho cô, mỗi lần một cao hơn: năm 1156 là Phu nhân, năm 1192 là Phi, năm 1281 là Thiên Phi. Cuối cùng, cô được gọi là Thiên Hậu, nghĩa là hoàng hậu của trời.",
                "The girl who kept being promoted",
                "Before she was a goddess, Thien Hau is believed to have been a real girl. Her name was Lin Moniang, and she lived in Fujian, China, around the tenth century. Legend says that during a typhoon she used her spiritual power to save members of her family. After her death, sailors began to worship her. Then the imperial court gave her titles, each one higher than the last: Lady in 1156, Princess in 1192, Princess of Heaven in 1281. In the end she was called Thien Hau, which means Empress of Heaven.",
                Wikipedia("Mazu", "Mazu", SecondRound),
                Wikipedia("Thien Hau Temple of Cholon", "Thien_Hau_Temple_of_Cholon", SecondRound))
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
                Wikipedia("Mê Linh Square", "M%C3%AA_Linh_Square")),
            Story("12d11104-1e81-5efd-8faf-a93fcf7b8fa3", poi, 2,
                "Bức tượng mang gương mặt bà Nhu?",
                "Tượng Hai Bà Trưng từng đứng ở đây có hình dáng rất lạ. Hai bà đứng trên một chiếc bệ ba chân: một chân giống vòi voi, hai chân kia giống chân voi. Nhưng người Sài Gòn lại bàn tán về khuôn mặt. Họ nói hai bà trông giống bà Ngô Đình Nhu, người cho dựng tượng, và có lời đồn rằng chính bà đã yêu cầu tạc theo mình. Lời đồn ấy không có bằng chứng. Nhưng nó đi theo bức tượng đến cùng: tháng 11 năm 1963, khi chính quyền sụp đổ, đám đông kéo tượng xuống.",
                "A statue with Madame Nhu's face?",
                "The statue of the Trung Sisters that once stood here had a very odd shape. The two sisters stood on a pedestal with three legs: one like an elephant's trunk, the other two like an elephant's legs. But Saigon talked about the faces. People said the sisters looked like Madame Nhu, who had put the statue up, and a rumour spread that she had asked for it. Nobody has proved the rumour. But it followed the statue to the end: in November 1963, when the government fell, a crowd tore it down.",
                Wikipedia("Mê Linh Square", "M%C3%AA_Linh_Square", SecondRound)),
            Story("a4a0160a-1eda-57ea-ac05-a5fc8a6a4ba6", poi, 3,
                "Ngón tay chỉ ra sông",
                "Hãy nhìn tay phải của Trần Hưng Đạo: ông đang chỉ qua sông Sài Gòn. Hải quân Việt Nam Cộng hòa chọn ông làm vị thánh bảo trợ, vì ông từng chỉ huy trận thủy chiến trên sông Bạch Đằng, đánh thắng quân Mông Cổ năm 1288. Bức tượng do ông Phạm Thông làm, dựng năm 1967. Khúc sông trước mặt cũng có chuyện riêng. Theo học giả Vương Hồng Sển, chính ở bến đối diện quảng trường này, tàu chiến Pháp đã thả neo khi đến đánh Sài Gòn năm 1859. Vị tướng thắng thủy chiến bây giờ đứng nhìn đúng chỗ đó.",
                "The finger that points at the river",
                "Look at the right hand of Tran Hung Dao: he is pointing across the Saigon River. The South Vietnamese navy chose him as its patron saint, because he commanded the river battle of Bach Dang, won against the Mongols in 1288. The statue is by Pham Thong and was put up in 1967. The water in front of it has a story too. According to the scholar Vuong Hong Sen, French warships anchored at the wharf opposite this square when they came to take Saigon in 1859. The general who won a river battle now looks out over that very spot.",
                Wikipedia("Mê Linh Square", "M%C3%AA_Linh_Square", SecondRound))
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
                Page("Famous Hotels", "Continental Saigon", "https://famoushotels.org/hotels/continental-saigon")),
            Story("a7383de7-42d4-554e-ac3e-5308d02cc276", poi, 3,
                "Một con đường, bốn cái tên",
                "Con đường trước khách sạn kể lại lịch sử thành phố chỉ bằng những cái tên. Khi người Pháp mới đến, nó chỉ là đường số 6. Sau đó, nó thành đường Catinat, theo tên một chiến hạm Pháp, mà chiến hạm ấy lại mang tên một vị thống chế. Sau khi người Pháp rời đi, năm 1955, nó được đặt tên là Tự Do. Sau tháng 4 năm 1975, nó đổi thành Đồng Khởi, như bây giờ. Khách sạn mở cửa năm 1880, nên đã đi qua ba trong bốn cái tên. Bản thân nó cũng đóng cửa mười năm, từ 1976 đến 1986, rồi được tu sửa và trở lại với tên Continental.",
                "One street, four names",
                "The street outside this hotel tells the history of the city through its names alone. When the French first came it was simply Street Number Six. Then it became Rue Catinat, after a French warship, which was itself named after a marshal. After the French had left, in 1955, it was called Tu Do, which means freedom. After April 1975 it became Dong Khoi, meaning general uprising, as it is today. The hotel opened in 1880, so it has lived through three of the four. It closed for ten years itself, from 1976 to 1986, and was then restored under the name Continental.",
                Wikipedia("Hotel Continental Saigon", "Hotel_Continental_Saigon", SecondRound),
                Wikipedia("Đồng Khởi Street", "%C4%90%E1%BB%93ng_Kh%E1%BB%9Fi_Street", SecondRound))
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
                Page("Tuổi Trẻ", "10 năm hoạt động, Đường sách TP.HCM thu trên 433 tỉ đồng", "https://tuoitre.vn/10-nam-hoat-dong-duong-sach-tp-hcm-thu-tren-433-ti-dong-20260108141811215.htm")),
            Story("e9b0a9a3-ddf0-5503-9a05-a92ace3d528a", poi, 2,
                "Con đường đổi tên ba lần",
                "Con đường này chỉ dài chừng hai trăm mét, nhưng đã đổi tên ba lần. Ban đầu nó là đường Hồng Kông. Năm 1897, người Pháp gọi nó là đường Cardis. Năm 1955, nó thành đường Nguyễn Hậu. Đến ngày 7 tháng 4 năm 2000, nó mang tên Nguyễn Văn Bình, vị tổng giám mục đầu tiên của Sài Gòn, người giữ chức suốt ba mươi lăm năm, từ 1960 đến 1995. Nhà thờ Đức Bà ở ngay bên cạnh. Tháng 9 năm 2026, một linh mục đề nghị ghi thêm chức giám mục hoặc tổng giám mục vào tên đường.",
                "The street that changed its name three times",
                "This street is only about two hundred metres long, but it has changed its name three times. At first it was Hong Kong Street. In 1897 the French called it Cardis Street. In 1955 it became Nguyen Hau Street. Since the seventh of April 2000 it has carried the name of Nguyen Van Binh, the first archbishop of Saigon, who served for thirty-five years, from 1960 to 1995. Notre-Dame Cathedral is right beside it. In September 2026 a priest suggested adding the title Bishop or Archbishop to the name of the street.",
                Page("VietNamNet", "Proposal seeks to honor archbishop in Ho Chi Minh City street name",
                    "https://vietnamnet.vn/en/proposal-seeks-to-honor-archbishop-in-ho-chi-minh-city-street-name-2557985.html", SecondRound),
                Wikipedia("Paul Nguyễn Văn Bình", "Paul_Nguy%E1%BB%85n_V%C4%83n_B%C3%ACnh", SecondRound)),
            Story("5ac807e7-6d29-5045-b47e-2b16bf4e590e", poi, 3,
                "Những đường sách đã biến mất",
                "Trước đường sách này, Sài Gòn từng có những đường sách khác, và chúng lần lượt biến mất. Trước năm 1975, sách cũ, sách mới bày bán ở góc Lê Lợi và Công Lý, nay là Nam Kỳ Khởi Nghĩa. Chợ sách ấy tan, thì ở góc Ký Con và Đặng Thị Nhu lại mọc lên một chỗ khác, rồi cũng hết vào đầu năm 1980. Đường Trần Huy Liệu cũng từng có một dãy quầy sách cũ, kéo dài gần hai thập kỷ rồi tàn. Theo một bài báo, vào những năm người ta phải ăn khoai mì thay gạo, quầy sách là nồi cơm của nhiều gia đình.",
                "The book streets that disappeared",
                "Before this book street, Saigon had others, and they vanished one after another. Before 1975 old and new books were sold at the corner of Le Loi and Cong Ly, now Nam Ky Khoi Nghia. When that market broke up, another grew at the corner of Ky Con and Dang Thi Nhu, and it was gone by early 1980. Tran Huy Lieu Street had a row of second-hand bookstalls too, which lasted almost twenty years and then faded away. According to one newspaper, in the years when people ate cassava instead of rice, a bookstall was what fed many families.",
                Page("Nông nghiệp và Môi trường", "Đường sách Nguyễn Văn Bình, lật trang ký ức Sài thành",
                    "https://nongnghiepmoitruong.vn/duong-sach-nguyen-van-binh--lat-trang-ky-uc-sai-thanh-d795613.html", SecondRound))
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
                wikipedia),
            Story("2c65b129-241d-54db-8446-2e61f7e47421", poi, 2,
                "Con voi đồng của vua Thái Lan",
                "Trong Thảo Cầm Viên có hai loại voi. Loại thứ nhất là voi thật. Loại thứ hai chỉ có một con, bằng đồng, cao một mét rưỡi và nặng hơn ba tấn. Đó là quà của vua Thái Lan, tặng năm 1930. Từ đó đến nay, con voi đồng đã chứng kiến nhiều chuyện. Những năm 1945 đến 1955, quân đội Pháp đóng trong vườn, và nhiều chuồng trại bị phá. Năm 1956, khu vườn mới mang cái tên Thảo Cầm Viên Sài Gòn. Bạn thử tìm con voi đồng xem, nó đứng cạnh ngôi đền.",
                "The bronze elephant from the King of Siam",
                "There are two kinds of elephant in this zoo. The first kind is real. Of the second kind there is only one: it is made of bronze, one and a half metres high, and weighs more than three tonnes. It was a gift from the King of Siam, today's Thailand, in 1930. The bronze elephant has seen a great deal since then. Between 1945 and 1955 French troops were stationed in the gardens and many enclosures were destroyed. In 1956 the gardens took the name they have today. See if you can find it. It stands beside the temple.",
                Page("VnExpress", "Thảo Cầm Viên xưa và nay",
                    "https://vnexpress.net/thao-cam-vien-xua-va-nay-4144995.html", SecondRound)),
            Story("56cbd6b0-66e8-5027-9c6a-ab1c4d3127b1", poi, 3,
                "Quán nước của biệt động",
                "Trong khuôn viên này có một quán nước tên là Nhan Hương, mở từ năm 1963. Thời chiến tranh, quán là một cơ sở bí mật của biệt động Sài Gòn. Ngày nay, quán được giữ gần như nguyên trạng để khách tham quan. Ngôi đền gần cổng cũng có hai cuộc đời. Người Pháp xây nó năm 1926 để tưởng niệm lính Việt chết vì nước Pháp trong Thế chiến thứ nhất. Sau năm 1954, nó trở thành đền thờ Quốc Tổ Hùng Vương.",
                "The commandos' café",
                "In these grounds there is a refreshment stall called Nhan Huong, open since 1963. During the war it was a secret base of the Saigon commandos, who fought against the southern government. Today it is kept almost as it was, for visitors to see. The temple near the gate has had two lives as well. The French built it in 1926 in memory of Vietnamese soldiers who died for France in the First World War. After 1954 it became a temple to the Hung Kings, the legendary founders of the nation.",
                Page("VnExpress", "Thảo Cầm Viên xưa và nay",
                    "https://vnexpress.net/thao-cam-vien-xua-va-nay-4144995.html", SecondRound))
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
                Wikipedia("Mariamman Temple, Ho Chi Minh City", "Mariamman_Temple,_Ho_Chi_Minh_City")),
            Story("733def19-39f0-540d-8a6e-55f4ec2e2c59", poi, 2,
                "Lời thì thầm vào bức tường đá",
                "Nếu vào đền, hãy đi vòng ra phía sau. Ở đó có một bức tường đá lớn. Sau khi khấn ở chính điện, người ta đến áp mặt và hai bàn tay lên đá, rồi thì thầm điều mình mong với nữ thần. Mỗi ngày hai lần, mười giờ sáng và năm giờ chiều, trong đền có lễ dâng lửa. Thầy tế cầm chiếc khay nhỏ đựng than hồng, đưa trước các vị thần và đọc kinh. Sau đó, mọi người hơ tay trên ngọn lửa rồi chạm nhẹ lên mặt. Tháng 10 năm 2025, ngôi đền được công nhận là di tích cấp thành phố.",
                "Whispering to the stone",
                "If you go in, walk around to the back. There is a large stone wall there. After praying in the main hall, people come and press their face and both hands against the stone, and whisper their wish to the goddess. Twice a day, at ten in the morning and five in the afternoon, there is a fire offering. The priest holds a small tray of glowing charcoal, waves it before the gods and recites prayers. Then everyone holds their hands over the flame and gently touches their face. In October 2025 the temple was recognised as a heritage site of the city.",
                Page("VietNamNet", "Daily fire offering and stone prayer rituals at Saigon's 100-year-old temple",
                    "https://vietnamnet.vn/en/daily-fire-offering-and-stone-prayer-rituals-at-saigon-s-100-year-old-temple-2477166.html", SecondRound)),
            Story("3deaaa44-047a-51ee-9148-25ddef91b861", poi, 3,
                "Từ một pho tượng trong căn nhà nhỏ",
                "Ngôi đền này bắt đầu rất nhỏ. Đầu những năm 1880, một người Tamil ở Sài Gòn dựng một căn nhà nhỏ để đặt pho tượng thần của mình. Sau đó, cộng đồng đưa thợ từ Madras, miền Nam Ấn Độ, sang xây ngôi đền như bạn thấy. Trong cộng đồng ấy có người Chettiar, nhiều người mở tiệm cho vay ở tận các làng ven sông Mê Kông. Sau năm 1975, ngôi đền được giao cho chính quyền địa phương trông coi. Từ giữa những năm 1990, người Tamil khá giả ở Malaysia và Singapore lại góp tiền giúp đền. Người Việt đến đây dâng hoa lài, hoa huệ, gạo và cả mì, và nhiều người thấy nữ thần này gần với Bà Đen.",
                "From one idol in a small house",
                "This temple began very small. In the early 1880s a Tamil man in Saigon built a little house to keep his idol in. Later the community brought craftsmen from Madras, in southern India, to build the temple you see. Among them were the Chettiars, who even opened moneylending businesses in villages along the Mekong. After 1975 the temple was handed over to the local authorities. Since the mid-1990s wealthy Tamils in Malaysia and Singapore have given money to support it. Vietnamese visitors bring jasmine, lilies, rice and even noodles, and many feel that this goddess is close to Ba Den, the Black Lady.",
                Page("Scroll.in", "Mariamman in Saigon: the story of Vietnam's most famous Hindu temple",
                    "https://scroll.in/magazine/1006862/mariamman-in-saigon-the-story-of-vietnams-most-famous-hindu-temple", SecondRound))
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
                Wikipedia("Bình Tây Market", "B%C3%ACnh_T%C3%A2y_Market")),
            Story("7d53f073-c145-5d61-86a1-fc50e19e441b", poi, 2,
                "Ngày Chợ Lớn im lặng",
                "Ngày 29 tháng 5 năm 1927, đám tang Quách Đàm đi từ nhà ông ra nghĩa trang Phú Thọ. Hơn một nghìn năm trăm tấm trướng và vòng hoa được gửi đến. Một tờ báo thời đó viết rằng thành phố vốn ồn ào bỗng chìm vào im lặng kính cẩn. Ba năm sau, bức tượng đồng của ông được khánh thành giữa chợ, trên đài phun nước. Trong tượng, một tay ông cầm tờ giấy hiến đất, tay kia cầm cuộn giấy ghi những việc thiện ông đã làm. Báo Pháp hồi ấy gọi ông là vua thương mại. Sau năm 1975, tượng bị hạ xuống và cất vào kho, đến năm 1992 mới được bày lại, nhưng ở Bảo tàng Mỹ thuật.",
                "The day Cholon fell silent",
                "On the twenty-ninth of May 1927 the funeral of Quach Dam went from his house to the cemetery at Phu Tho. More than fifteen hundred banners and wreaths had been sent. A newspaper of the time wrote that the usually noisy city descended into respectful silence. Three years later his bronze statue was unveiled in the middle of the market, above a fountain. In one hand he holds the deed that gave the land, in the other a scroll of his good works. French newspapers called him the king of commerce. After 1975 the statue was put into storage. It was shown again in 1992, but at the Museum of Fine Arts.",
                Page("Historic Vietnam (Tim Doling)", "Quach Dam – Cho Lon's \"King of Commerce\"",
                    "https://www.historicvietnam.com/quach-dam/", SecondRound),
                Page("Saigoneer", "The Story of Quách Đàm, the Man Who Shaped Modern Chợ Lớn, Part 2",
                    "https://saigoneer.com/saigon-heritage/1816-quach-dam-the-man-who-shaped-modern-ch-l-n-part-21", SecondRound)),
            Story("212f309a-a779-5435-bca7-d44b65901e83", poi, 3,
                "Bốn mặt đồng hồ và mái ngói âm dương",
                "Hãy lùi ra và nhìn lên tháp. Trên đó có bốn mặt đồng hồ, nên đứng hướng nào cũng biết giờ, và có hai con rồng canh giữ. Mái chợ lợp ngói âm dương, trang trí rồng và phượng. Nhìn rất Trung Hoa, nhưng người vẽ kiểu lại là một kiến trúc sư Pháp. Cuối năm 2016, chợ đóng cửa để sửa chữa lớn, tốn hơn một trăm tỉ đồng, và giữ nguyên dáng cũ. Giữa tháng 11 năm 2018, chợ mở lại, với hơn một nghìn bốn trăm sạp trên hai tầng. Đây là chợ bán sỉ lớn nhất thành phố.",
                "Four clock faces and a yin-yang roof",
                "Step back and look up at the tower. It has four clock faces, so you can read the time from any side, and two dragons keep watch. The roofs are laid with yin-yang tiles and decorated with dragons and phoenixes. It looks very Chinese, yet the man who designed it was a French architect. At the end of 2016 the market closed for major repairs, which cost more than one hundred billion dong and kept its old shape. It reopened in the middle of November 2018, with more than fourteen hundred stalls on two floors. This is a wholesale market, the largest in the city.",
                Page("Việt Nam News", "Through the lens: 90-year-old Bình Tây Market reopens after renovation",
                    "https://vietnamnews.vn/life-style/480224/through-the-lens-90-year-old-binh-tay-market-reopens-after-renovation.html", SecondRound))
        ];
    }
}
