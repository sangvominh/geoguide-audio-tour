using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.Data.Seed;

public static class PoiSeedData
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
            Latitude = 10.7720,
            Longitude = 106.6983,
            TriggerRadiusMeters = 80,
            Priority = 1,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Nhà thờ Đức Bà",
            Description = "Nhà thờ Đức Bà Sài Gòn với kiến trúc Pháp tiêu biểu.",
            Latitude = 10.7798,
            Longitude = 106.6990,
            TriggerRadiusMeters = 90,
            Priority = 2,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("5807657e-240d-42cb-b6e8-b46fd35652ce"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Công viên Tao Đàn",
            Description = "Công viên xanh phù hợp cho đi bộ và thư giãn.",
            // OpenStreetMap way 500888743. The park is about 400 m wide.
            Latitude = 10.774522,
            Longitude = 106.692805,
            TriggerRadiusMeters = 150,
            Priority = 3,
            CategoryKey = "park",
            CategoryLabel = "Công viên",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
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
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("91f6b815-2206-532a-8ccf-09a5bbc21843"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Phố ẩm thực Vĩnh Khánh",
            Description = "Con phố dài khoảng một cây số với nhiều quán ốc và hải sản, đông nhất vào buổi tối.",
            // OpenStreetMap way 32587472: the end of the street near Bến Vân Đồn.
            Latitude = 10.764192,
            Longitude = 106.701314,
            TriggerRadiusMeters = 40,
            Priority = 1,
            CategoryKey = "food-street",
            CategoryLabel = "Ẩm thực",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("dacaea97-3acd-599f-8913-193a2acf6f30"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Phát",
            Description = "Quán ốc và hải sản bình dân ở số 361 Vĩnh Khánh.",
            // OpenStreetMap node 2954494133; 8 m from the Google Maps position.
            Latitude = 10.761912,
            Longitude = 106.702156,
            TriggerRadiusMeters = 25,
            Priority = 2,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Thảo",
            Description = "Quán ốc ở số 383 Vĩnh Khánh, khởi đầu từ một xe ốc nhỏ.",
            // Google Maps position, worked out from the map embedded at ghiensaigon.com/oc-thao-quan-4.
            Latitude = 10.761685,
            Longitude = 106.702364,
            TriggerRadiusMeters = 25,
            Priority = 3,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Vũ",
            Description = "Quán ốc và hải sản ở số 37 Vĩnh Khánh.",
            // Google Maps position from wanderlog.com/place/details/1082842; 5 m from OpenStreetMap node 9584833474.
            Latitude = 10.761393,
            Longitude = 106.702695,
            TriggerRadiusMeters = 30,
            Priority = 4,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("79a73bbb-3938-56cf-b796-d9be2a121cc4"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Oanh",
            Description = "Quán ốc hơn hai mươi năm tuổi ở số 534 Vĩnh Khánh, có tên trong cẩm nang Michelin.",
            // Google Maps position from wanderlog.com/place/details/400429 and restaurantguru.com; the Michelin Guide puts it 34 m away.
            Latitude = 10.760994,
            Longitude = 106.703174,
            TriggerRadiusMeters = 35,
            Priority = 5,
            CategoryKey = "food-street",
            CategoryLabel = "Ốc và hải sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Lãng Quán",
            Description = "Quán nhậu và lẩu nướng mở khuya ở số 531 Vĩnh Khánh.",
            // Google Maps position, worked out from the map embedded at ghiensaigon.com/lang-quan.
            Latitude = 10.761118,
            Longitude = 106.705416,
            TriggerRadiusMeters = 30,
            Priority = 6,
            CategoryKey = "food-street",
            CategoryLabel = "Quán nhậu",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bún thịt nướng Cô Nga",
            Description = "Quán bún thịt nướng ở số 14 Vĩnh Khánh.",
            // Google Maps position from wanderlog.com/place/details/6344354; 9 m from OpenStreetMap node 13555998781.
            Latitude = 10.760789,
            Longitude = 106.706806,
            TriggerRadiusMeters = 30,
            Priority = 7,
            CategoryKey = "food-street",
            CategoryLabel = "Món bún",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-25T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("97076944-e23c-593b-9465-879238695de6"),
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bưu điện Trung tâm Sài Gòn",
            Description = "Tòa bưu điện xây cuối thế kỷ 19, vẫn đang phục vụ người gửi thư.",
            // OpenStreetMap way 39514793. A small radius, because the cathedral is 110 m away.
            Latitude = 10.779956,
            Longitude = 106.699992,
            TriggerRadiusMeters = 45,
            Priority = 5,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z")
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
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z")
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
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z")
        }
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
