using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.Data.Seed;

public static class PoiSeedData
{
    public static readonly Poi[] All = BuildPois();

    public static readonly PoiTenant[] Tenants =
    [
        new()
        {
            Id = PoiTenant.DemoTenantId,
            Name = "Demo POI Tenant",
            Slug = "demo-poi-tenant",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = PoiTenant.VinhKhanhTenantId,
            Name = "Vinh Khanh Food Street",
            Slug = "vinh-khanh-food-street",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        }
    ];

    private static Poi[] BuildPois()
    {
        Poi[] pois =
        [
        new()
        {
            Id = Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
            TenantId = PoiTenant.DemoTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Chợ Bến Thành",
            Description = "Khu chợ nổi tiếng ở trung tâm Thành phố Hồ Chí Minh.",
            Latitude = 10.7720,
            Longitude = 106.6983,
            TriggerRadiusMeters = 80,
            Priority = 1,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            ImageUrl = "https://images.unsplash.com/photo-1555921015-5532091f6026",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
            TenantId = PoiTenant.DemoTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Nhà thờ Đức Bà",
            Description = "Nhà thờ Đức Bà Sài Gòn với kiến trúc Pháp tiêu biểu.",
            Latitude = 10.7798,
            Longitude = 106.6990,
            TriggerRadiusMeters = 90,
            Priority = 2,
            CategoryKey = "attraction",
            CategoryLabel = "Tham quan",
            ImageUrl = "https://images.unsplash.com/photo-1583417267826-aebc4d1542e1",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("5807657e-240d-42cb-b6e8-b46fd35652ce"),
            TenantId = PoiTenant.DemoTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Công viên Tao Đàn",
            Description = "Công viên xanh phù hợp cho đi bộ và thư giãn.",
            Latitude = 10.7778,
            Longitude = 106.6927,
            TriggerRadiusMeters = 100,
            Priority = 3,
            CategoryKey = "park",
            CategoryLabel = "Công viên",
            ImageUrl = "https://images.unsplash.com/photo-1506744038136-46273834b3fb",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
            TenantId = PoiTenant.DemoTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bảo tàng Thành phố Hồ Chí Minh",
            Description = "Bảo tàng giới thiệu lịch sử và văn hóa thành phố.",
            Latitude = 10.7765,
            Longitude = 106.7010,
            TriggerRadiusMeters = 75,
            Priority = 4,
            CategoryKey = "museum",
            CategoryLabel = "Bảo tàng",
            ImageUrl = "https://images.unsplash.com/photo-1518998053901-5348d3961a04",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("347dca58-717a-44cc-a470-0d12d2f039d1"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Ốc Vĩnh Khánh 198",
            Description = "Quán ốc mở cửa buổi tối, phục vụ các món ốc nướng, hấp và xào.",
            Latitude = 10.7599,
            Longitude = 106.6813,
            TriggerRadiusMeters = 45,
            Priority = 1,
            CategoryKey = "food-street",
            CategoryLabel = "Ẩm thực",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("15fc7351-ee99-461d-8c56-8f7e181b5ee1"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bò Lá Lốt Cô Lan",
            Description = "Quán bò lá lốt và đồ nướng vỉ than, thích hợp cho nhóm bạn đi ăn tối.",
            Latitude = 10.7604,
            Longitude = 106.6818,
            TriggerRadiusMeters = 40,
            Priority = 2,
            CategoryKey = "food-street",
            CategoryLabel = "Ẩm thực",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Trà Chanh Sinh Viên 99",
            Description = "Quán nước và đồ ăn vặt được các bạn trẻ quanh khu vực yêu thích.",
            Latitude = 10.7608,
            Longitude = 106.6808,
            TriggerRadiusMeters = 35,
            Priority = 3,
            CategoryKey = "food-street",
            CategoryLabel = "Ăn vặt",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("ba80c3f5-fbbf-4586-b70c-55f70b2787de"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Nướng Dạ Tối 24h",
            Description = "Xe đồ nướng ban đêm với thịt xiên, bạch tuộc và rau củ.",
            Latitude = 10.7595,
            Longitude = 106.6804,
            TriggerRadiusMeters = 30,
            Priority = 4,
            CategoryKey = "food-street",
            CategoryLabel = "Đồ nướng",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("a4134f4e-0e41-447d-b791-403743213e0d"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Cháo Sườn Đêm Phú Định",
            Description = "Quán cháo sườn mở từ sớm và bán đến khuya.",
            Latitude = 10.7613,
            Longitude = 106.6812,
            TriggerRadiusMeters = 35,
            Priority = 5,
            CategoryKey = "food-street",
            CategoryLabel = "Món nước",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("daeb6942-24d9-4d7e-89ec-b4836afefdae"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bánh Tráng Nướng KTX",
            Description = "Xe bánh tráng nướng phong cách Đà Lạt.",
            Latitude = 10.7601,
            Longitude = 106.6799,
            TriggerRadiusMeters = 25,
            Priority = 6,
            CategoryKey = "food-street",
            CategoryLabel = "Ăn vặt",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("c2bfa8d1-331d-4a6d-809f-01c1b248699c"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Bún Thái Hải Sản Cô Mây",
            Description = "Quán bún Thái hải sản vị chua cay.",
            Latitude = 10.7610,
            Longitude = 106.6822,
            TriggerRadiusMeters = 45,
            Priority = 7,
            CategoryKey = "food-street",
            CategoryLabel = "Món nước",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("31ab5dfa-4db0-4f37-b280-d82d01f5c34c"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Kem Cuộn Đêm Sài Gòn",
            Description = "Quầy kem cuộn và món tráng miệng cho khách sau bữa tối.",
            Latitude = 10.7592,
            Longitude = 106.6819,
            TriggerRadiusMeters = 30,
            Priority = 8,
            CategoryKey = "food-street",
            CategoryLabel = "Tráng miệng",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("99d5b24a-8ef9-48cf-ad63-c4b5107f8b25"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Phá Lấu Hẻm 99",
            Description = "Hàng phá lấu mang phong vị đường phố.",
            Latitude = 10.7615,
            Longitude = 106.6803,
            TriggerRadiusMeters = 40,
            Priority = 9,
            CategoryKey = "food-street",
            CategoryLabel = "Đặc sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8"),
            TenantId = PoiTenant.VinhKhanhTenantId,
            ApprovalStatus = PoiApprovalStatus.Approved,
            Name = "Mì Trộn Phố Đêm",
            Description = "Quán mì trộn và hoành thánh.",
            Latitude = 10.7606,
            Longitude = 106.6828,
            TriggerRadiusMeters = 35,
            Priority = 10,
            CategoryKey = "food-street",
            CategoryLabel = "Đặc sản",
            IsActive = true,
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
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
