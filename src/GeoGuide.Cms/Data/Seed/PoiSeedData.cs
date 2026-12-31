using GeoGuide.Cms.Models;
using GeoGuide.Shared;
using static GeoGuide.Cms.Data.Seed.SourceSeedData;

namespace GeoGuide.Cms.Data.Seed;

public static partial class PoiSeedData
{
    public static readonly Poi[] All = BuildPois();

    private static Poi[] BuildPois()
    {
        Poi[] pois =
        [
        new()
        {
            Id = Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Chợ Bến Thành",
            Description = "Khu chợ nổi tiếng ở trung tâm Thành phố Hồ Chí Minh.",
            // The middle of the market; the radius reaches the south gate.
            Latitude = 10.77253,
            Longitude = 106.698037,
            TriggerRadiusMeters = 110,
            Priority = 1,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Wikipedia("Bến Thành Market", "B%E1%BA%BFn_Th%C3%A0nh_Market"),
                Map("way/39514795")
            ]
        },
        new()
        {
            Id = Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Nhà thờ Đức Bà",
            Description = "Nhà thờ Đức Bà Sài Gòn với kiến trúc Pháp tiêu biểu.",
            Latitude = 10.779733,
            Longitude = 106.699039,
            TriggerRadiusMeters = 90,
            Priority = 2,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("hddmvn.net", "Lịch sử Nhà thờ Đức Bà Sài Gòn", "https://hddmvn.net/lich-su-nha-tho-duc-ba-sai-gon/"),
                Wikipedia("Notre-Dame Cathedral Basilica of Saigon", "Notre-Dame_Cathedral_Basilica_of_Saigon"),
                Map("way/801950766")
            ]
        },
        new()
        {
            Id = Guid.Parse("5807657e-240d-42cb-b6e8-b46fd35652ce"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Công viên Tao Đàn",
            Description = "Công viên rộng khoảng mười héc ta, vốn là khu vườn của dinh Toàn quyền.",
            // OpenStreetMap way 500888743. The park is about 400 m wide.
            Latitude = 10.774522,
            Longitude = 106.692805,
            TriggerRadiusMeters = 150,
            Priority = 3,
            CategoryKey = "park",
            CategoryLabel = "Công viên",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Wikipedia("Tao Đàn Park", "Tao_%C4%90%C3%A0n_Park"),
                Map("way/500888743")
            ]
        },
        new()
        {
            Id = Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bảo tàng Thành phố Hồ Chí Minh",
            Description = "Bảo tàng giới thiệu lịch sử và văn hóa thành phố.",
            // OpenStreetMap way 802105071.
            Latitude = 10.775911,
            Longitude = 106.699621,
            TriggerRadiusMeters = 75,
            Priority = 4,
            CategoryKey = "museum",
            CategoryLabel = "Bảo tàng",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Wikipedia("Museum of Ho Chi Minh City", "Museum_of_Ho_Chi_Minh_City"),
                Map("way/802105071")
            ]
        },
        new()
        {
            Id = Guid.Parse("91f6b815-2206-532a-8ccf-09a5bbc21843"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Phố ẩm thực Vĩnh Khánh",
            Description = "Con phố nổi tiếng với ốc và hải sản, sôi động từ chiều đến khuya.",
            // OpenStreetMap way 32587472: the end of the street near Bến Vân Đồn.
            Latitude = 10.764192,
            Longitude = 106.701314,
            TriggerRadiusMeters = 40,
            Priority = 1,
            CategoryKey = "food-street",
            CategoryLabel = "Ẩm thực",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("VOH", "Phố ốc Vĩnh Khánh vào danh sách 31 con đường hấp dẫn nhất thế giới 2025", "https://voh.com.vn/du-lich/pho-oc-vinh-khanh-vao-danh-sach-31-con-duong-hap-dan-nhat-the-gioi-2025-639090.html"),
                Page("Tuổi Trẻ", "Phố ẩm thực Vĩnh Khánh nhộn nhịp ngày cuối tuần", "https://tuoitre.vn/pho-am-thuc-vinh-khanh-nhon-nhip-ngay-cuoi-tuan-20180331202940493.htm"),
                Map("way/32587472")
            ]
        },
        new()
        {
            Id = Guid.Parse("dacaea97-3acd-599f-8913-193a2acf6f30"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Phát",
            Description = "Quán ốc và hải sản bình dân ở số 361 Vĩnh Khánh.",
            // OpenStreetMap node 2954494133. Hidden: no page was found that supports what the narration said.
            Latitude = 10.761912,
            Longitude = 106.702156,
            TriggerRadiusMeters = 25,
            Priority = 2,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources = [Map("node/2954494133")]
        },
        new()
        {
            Id = Guid.Parse("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Thảo",
            Description = "Quán ốc ở số 383 Vĩnh Khánh.",
            // Hidden: its only known position came from Google Maps, which may not be stored. This is a point on the street (OpenStreetMap way 32578226).
            Latitude = 10.760856,
            Longitude = 106.704643,
            TriggerRadiusMeters = 25,
            Priority = 3,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("MIA.vn", "Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4", "https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606")
            ]
        },
        new()
        {
            Id = Guid.Parse("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Vũ",
            Description = "Quán ốc và hải sản ở số 37 Vĩnh Khánh.",
            Latitude = 10.761436,
            Longitude = 106.702672,
            TriggerRadiusMeters = 30,
            Priority = 4,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("Vinpearl", "Ăn sạch 11+ quán ngon phố ẩm thực Vĩnh Khánh chỉ thổ địa mới biết", "https://vinpearl.com/vi/an-sach-11-quan-ngon-pho-am-thuc-vinh-khanh-chi-tho-dia-moi-biet"),
                Page("MIA.vn", "Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4", "https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606"),
                Map("node/9584833474")
            ]
        },
        new()
        {
            Id = Guid.Parse("79a73bbb-3938-56cf-b796-d9be2a121cc4"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Oanh",
            Description = "Quán ốc ở số 534 Vĩnh Khánh, có tên trong cẩm nang Michelin 2026.",
            // The position that the Michelin Guide publishes. OpenStreetMap has the shop beside Ốc Vũ, 90 m away.
            Latitude = 10.760723,
            Longitude = 106.703309,
            TriggerRadiusMeters = 35,
            Priority = 5,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("MICHELIN Guide", "Ốc Oanh", "https://guide.michelin.com/en/ho-chi-minh/ho-chi-minh_2978179/restaurant/oc-oanh"),
                Page("Vinpearl", "Ăn sạch 11+ quán ngon phố ẩm thực Vĩnh Khánh chỉ thổ địa mới biết", "https://vinpearl.com/vi/an-sach-11-quan-ngon-pho-am-thuc-vinh-khanh-chi-tho-dia-moi-biet"),
                Page("MICHELIN Guide", "Ốc Oanh", "https://guide.michelin.com/en/ho-chi-minh/ho-chi-minh_2978179/restaurant/oc-oanh") with { Use = SourceUses.Location }
            ]
        },
        new()
        {
            Id = Guid.Parse("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Lãng Quán",
            Description = "Quán nhậu và lẩu nướng mở khuya ở số 531 Vĩnh Khánh.",
            // Hidden: its only known position came from Google Maps, which may not be stored. This is a point on the street (OpenStreetMap way 32578226).
            Latitude = 10.760856,
            Longitude = 106.704643,
            TriggerRadiusMeters = 30,
            Priority = 6,
            CategoryKey = "food-street",
            CategoryLabel = "Quán nhậu",
            IsActive = false,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("MIA.vn", "Phố ẩm thực Vĩnh Khánh, địa điểm ăn chơi quen thuộc của giới trẻ quận 4", "https://mia.vn/cam-nang-du-lich/pho-am-thuc-vinh-khanh-14606")
            ]
        },
        new()
        {
            Id = Guid.Parse("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bún thịt nướng Cô Nga",
            Description = "Quán bún thịt nướng ở số 14 Vĩnh Khánh.",
            Latitude = 10.760835,
            Longitude = 106.706738,
            TriggerRadiusMeters = 30,
            Priority = 7,
            CategoryKey = "food-street",
            CategoryLabel = "Món bún",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("Wanderlog", "Bún Thịt Nướng Cô Nga - Vĩnh Khánh", "https://wanderlog.com/place/details/6344354"),
                Map("node/13555998781")
            ]
        },
        new()
        {
            Id = Guid.Parse("97076944-e23c-593b-9465-879238695de6"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bưu điện Trung tâm Sài Gòn",
            Description = "Tòa bưu điện xây cuối thế kỷ 19, vẫn đang phục vụ người gửi thư.",
            // OpenStreetMap way 39514793. The radius reaches the street in front, 58 m from the middle, but not the cathedral.
            Latitude = 10.779956,
            Longitude = 106.699992,
            TriggerRadiusMeters = 75,
            Priority = 5,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Wikipedia("Saigon Central Post Office", "Saigon_Central_Post_Office"),
                Map("way/39514793")
            ]
        },
        new()
        {
            Id = Guid.Parse("68609aa7-15af-5aa8-9403-bb95b1778b4b"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Dinh Độc Lập",
            Description = "Dinh thự do kiến trúc sư Ngô Viết Thụ thiết kế, nơi chiến tranh kết thúc ngày 30 tháng 4 năm 1975.",
            // OpenStreetMap way 39598493. The radius reaches the main gate, about 150 m from the building.
            Latitude = 10.777035,
            Longitude = 106.695488,
            TriggerRadiusMeters = 170,
            Priority = 6,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("VnExpress", "Bốn năm xây dựng Dinh Độc Lập", "https://vnexpress.net/bon-nam-xay-dung-dinh-doc-lap-5138776.html"),
                Page("VnExpress", "Cẩm nang du lịch Dinh Độc Lập", "https://vnexpress.net/cam-nang-du-lich-dinh-doc-lap-4875331.html"),
                Map("way/39598493")
            ]
        },
        new()
        {
            Id = Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Nhà hát Thành phố",
            Description = "Nhà hát khánh thành năm 1900 ở Công trường Lam Sơn, từng là trụ sở Quốc hội.",
            // OpenStreetMap way 801710792.
            Latitude = 10.776744,
            Longitude = 106.703249,
            TriggerRadiusMeters = 60,
            Priority = 7,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            Sources =
            [
                Page("Historic Vietnam (Tim Doling)", "The Municipal Theatre", "https://historicvietnam.com/the-municipal-theatre"),
                Wikipedia("Ho Chi Minh City Opera House", "Ho_Chi_Minh_City_Opera_House"),
                Map("way/801710792")
            ]
        },
        .. BuildStoryPlaces()
        ];

        foreach (var poi in pois)
        {
            poi.CreatedAt = poi.UpdatedAt;
            if (poi.CooldownMinutes == 0)
            {
                poi.CooldownMinutes = 15;
            }
        }

        return pois;
    }
}
