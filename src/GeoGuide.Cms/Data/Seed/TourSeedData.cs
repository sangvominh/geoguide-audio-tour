using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.Data.Seed;

public static class TourSeedData
{
    public static readonly Tour[] Tours =
    [
        new()
        {
            Id = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            Name = "Điểm đến trung tâm Sài Gòn",
            Description = "Tuyến tham quan nhanh gồm chợ, nhà thờ và bảo tàng ở trung tâm thành phố.",
            ThumbnailUrl = "https://example.com/images/tour-sai-gon-central.jpg",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-04-09T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            Name = "Phố ẩm thực Vĩnh Khánh",
            Description = "Tuyến ẩm thực buổi tối ở khu Vĩnh Khánh.",
            ThumbnailUrl = "https://example.com/images/tour-vinh-khanh-food-walk.jpg",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        }
    ];

    public static readonly TourPoiMapping[] TourPoiMappings =
    [
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"),
            OrderIndex = 1
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
            OrderIndex = 2
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
            OrderIndex = 3
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("347dca58-717a-44cc-a470-0d12d2f039d1"),
            OrderIndex = 1
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("15fc7351-ee99-461d-8c56-8f7e181b5ee1"),
            OrderIndex = 2
        }
    ];
}
