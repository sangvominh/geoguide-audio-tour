using GeoGuide.Cms.Models;
using static GeoGuide.Cms.Data.Seed.SourceSeedData;

namespace GeoGuide.Cms.Data.Seed;

public static partial class PoiSeedData
{
    /// <summary>Places that have stories only. Their sources are the ones of the stories, plus the map for the position.</summary>
    private static Poi[] BuildStoryPlaces() =>
    [
        StoryPlace("6e885a0f-7f5e-5873-9063-32bb355f783b", "Trụ sở Ủy ban nhân dân Thành phố",
            "Tòa thị chính cũ của Sài Gòn, mở cửa năm 1909.",
            10.776587, 106.700918, 60, 8, "attraction", "Tham quan", "way/341504305"),
        StoryPlace("94e395f5-92b3-5a2e-85c2-cd1fc7140366", "Phố đi bộ Nguyễn Huệ",
            "Con đường nằm trên một con kênh đã lấp, nay dành cho người đi bộ.",
            10.773720, 106.704046, 90, 9, "attraction", "Tham quan", "relation/4851995"),
        StoryPlace("3933356b-12be-5f20-81bc-773dd38408f1", "Khách sạn Continental",
            "Khách sạn mở cửa năm 1880, nơi các phóng viên từng tụ về.",
            10.777065, 106.702803, 40, 10, "attraction", "Tham quan", "relation/2204742"),
        StoryPlace("5fd2bfe0-7ebb-584a-a93f-51f99711cfef", "Đường Sách Nguyễn Văn Bình",
            "Con đường nhỏ chỉ bán sách, cạnh Bưu điện.",
            10.780574, 106.699695, 40, 11, "attraction", "Tham quan", "node/11708010270"),
        StoryPlace("269136a0-1a33-5c6d-97ba-d62f633d8e63", "Công trường Mê Linh",
            "Quảng trường bên sông Sài Gòn, có tượng Trần Hưng Đạo.",
            10.775309, 106.706299, 70, 12, "attraction", "Tham quan", "way/193085674"),
        StoryPlace("b14350c2-9d7a-59a0-badd-a8551735b4cc", "Hồ Con Rùa",
            "Hồ nước giữa vòng xoay, tên chính thức là Công trường Quốc tế.",
            10.782611, 106.695933, 70, 13, "attraction", "Tham quan", "way/465070593"),
        StoryPlace("bf3b357d-ae29-583a-a46e-225bb863b27d", "Bảo tàng Chứng tích Chiến tranh",
            "Bảo tàng về chiến tranh ở Việt Nam, mở cửa từ tháng 9 năm 1975.",
            10.779365, 106.692281, 70, 14, "museum", "Bảo tàng", "way/186249226"),
        StoryPlace("df4602d3-e78b-5782-9989-7790e997320b", "Bảo tàng Mỹ thuật",
            "Biệt thự cũ của gia đình Hui Bon Hoa, nay là bảo tàng.",
            10.769596, 106.699270, 70, 15, "museum", "Bảo tàng", "way/802157425"),
        StoryPlace("64a399fa-f9e3-595e-93df-4779068cba44", "Đền Mariamman",
            "Ngôi đền Ấn Độ giáo xây cuối thế kỷ 19, gần chợ Bến Thành.",
            10.772285, 106.695558, 45, 16, "temple", "Đền chùa", "way/187949849"),
        StoryPlace("b263eb11-a1ac-5457-bb87-4c30597cd507", "Cầu Mống",
            "Cây cầu sắt do hãng Eiffel xây năm 1881 và 1882, nay dành cho người đi bộ.",
            10.768043, 106.703701, 60, 17, "attraction", "Tham quan", "way/286297477"),
        StoryPlace("edc288ca-a186-5d0e-8d75-7bbe01bbe825", "Bến Nhà Rồng",
            "Trụ sở cũ của một hãng tàu Pháp, nay là bảo tàng về Chủ tịch Hồ Chí Minh.",
            10.768250, 106.706809, 120, 18, "museum", "Bảo tàng", "way/808022726"),
        StoryPlace("a406bbbb-c440-5f35-a6d9-af518425321e", "Bảo tàng Lịch sử",
            "Bảo tàng đầu tiên của Sài Gòn, mở cửa năm 1929.",
            10.787972, 106.704956, 75, 19, "museum", "Bảo tàng", "relation/17758150"),
        StoryPlace("8c48941c-5dd9-55ab-a896-62de678c4967", "Thảo Cầm Viên",
            "Sở thú và vườn cây lập năm 1864.",
            10.787842, 106.706330, 165, 20, "park", "Công viên", "way/32735038"),
        StoryPlace("22d6e1db-38c1-5f3e-9541-1cdf679c0556", "Chùa Ngọc Hoàng",
            "Ngôi chùa thờ Ngọc Hoàng, do một thương nhân gốc Quảng Đông lập.",
            10.791528, 106.697687, 70, 21, "temple", "Đền chùa", "way/1272651080"),
        StoryPlace("2d1b290b-5f20-5847-a970-45b071046a5d", "Nhà thờ Tân Định",
            "Nhà thờ màu hồng, có tháp chuông cao hơn 52 mét.",
            10.788360, 106.690642, 70, 22, "church", "Nhà thờ", "way/60118189"),
        StoryPlace("3a8003f7-ba71-5fdb-87f8-72583d1a0080", "Nhà thờ Huyện Sỹ",
            "Nhà thờ do một đại điền chủ góp đất và tiền để xây.",
            10.768609, 106.688957, 65, 23, "church", "Nhà thờ", "way/907280822"),
        StoryPlace("e85cdd6b-d177-5ad7-9702-0cb2ad31633b", "Chùa Bà Thiên Hậu",
            "Ngôi miếu thờ nữ thần của người đi biển, trong Chợ Lớn.",
            10.753564, 106.661192, 50, 24, "temple", "Đền chùa", "way/1497050780"),
        StoryPlace("c854d2ce-2a97-5ffb-a97b-26c6c3fba913", "Chợ Bình Tây",
            "Ngôi chợ lớn nhất Chợ Lớn, khánh thành năm 1928.",
            10.749297, 106.650728, 90, 25, "attraction", "Tham quan", "relation/2552505"),
        StoryPlace("6b73c26e-389f-5854-9058-e237a902bd7a", "Tòa nhà 22 Lý Tự Trọng",
            "Tòa nhà có sân thượng trong bức ảnh trực thăng nổi tiếng tháng 4 năm 1975.",
            10.778480, 106.701240, 45, 26, "attraction", "Tham quan", "way/801710772", SecondRound),
        StoryPlace("c377114c-d00f-53b6-96ec-6f744326e078", "Khách sạn Rex",
            "Khách sạn ở góc Lê Lợi và Nguyễn Huệ, nơi họp báo của quân đội Mỹ thời chiến.",
            10.775581, 106.701067, 60, 27, "attraction", "Tham quan", "way/39598474", SecondRound),
        StoryPlace("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3", "Khách sạn Caravelle",
            "Khách sạn mở cửa đêm Giáng sinh năm 1959, từng là tòa nhà cao nhất Sài Gòn.",
            10.776148, 106.703610, 50, 28, "attraction", "Tham quan", "way/39598465", SecondRound),
        StoryPlace("4ef3047a-0b7f-5747-afcb-b45894bc1dc3", "Khách sạn Majestic",
            "Khách sạn bên sông Sài Gòn, ở đầu đường Đồng Khởi, xây năm 1925.",
            10.772930, 106.706071, 60, 29, "attraction", "Tham quan", "way/193142038", SecondRound),
        StoryPlace("7655b46e-588f-5bed-bd36-60519a6e4a39", "Chùa Xá Lợi",
            "Ngôi chùa có tháp chuông 32 mét, gắn với phong trào Phật giáo năm 1963.",
            10.778060, 106.686482, 60, 30, "temple", "Đền chùa", "way/225209627", SecondRound),
        StoryPlace("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140", "Nhà thờ Cha Tam",
            "Nhà thờ Thánh Phanxicô Xaviê trong Chợ Lớn, khánh thành năm 1902.",
            10.752038, 106.653949, 80, 31, "church", "Nhà thờ", "way/1482251693", SecondRound),
        StoryPlace("24bf0501-14e7-5092-91f8-4af9648bea4e", "Lăng Ông Bà Chiểu",
            "Lăng Tả quân Lê Văn Duyệt, vị tổng trấn được người miền Nam kính trọng.",
            10.801832, 106.697001, 80, 32, "attraction", "Tham quan", "way/474635027", SecondRound)
    ];

    private static Poi StoryPlace(
        string id, string name, string description, double latitude, double longitude, int radius, int priority,
        string categoryKey, string categoryLabel, string mapElement, DateOnly? mapReadOn = null)
    {
        var poiId = Guid.Parse(id);
        return new()
        {
            Id = poiId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = name,
            Description = description,
            Latitude = latitude,
            Longitude = longitude,
            TriggerRadiusMeters = radius,
            Priority = priority,
            CategoryKey = categoryKey,
            CategoryLabel = categoryLabel,
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                .. PoiStorySeedData.All.Where(s => s.PoiId == poiId).SelectMany(s => s.Sources).DistinctBy(s => s.Url),
                Map(mapElement, mapReadOn)
            ]
        };
    }
}
