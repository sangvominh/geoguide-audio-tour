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
            Description = "Bảy nơi nổi tiếng ở trung tâm, đi một mạch từ chợ Bến Thành tới Dinh Độc Lập, không phải quay lại.",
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
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-04-16T03:30:00Z")
        },
        new()
        {
            Id = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            Name = "Từ con kênh xưa ra bến cảng",
            Description = "Đi từ Nhà hát Thành phố, dọc con đường từng là kênh, ra bờ sông và Bến Nhà Rồng.",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-12-28T00:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("54fb8951-1a45-531f-91d0-c3d9d1ef8f33"),
            Name = "Phóng viên và khách sạn xưa",
            Description = "Từ mái nhà trong bức ảnh trực thăng năm 1975, qua những khách sạn phóng viên từng lui tới, rồi xuôi đường Đồng Khởi ra bờ sông.",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-12-31T01:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-12-31T01:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("dd4c02b5-e4f0-5565-b8bb-27babaf9efde"),
            Name = "Dạo Chợ Lớn",
            Description = "Từ chùa Bà Thiên Hậu qua nhà thờ Cha Tam tới chợ Bình Tây, ba nơi của Chợ Lớn.",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-12-31T02:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-12-31T02:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("6a2b9593-b19a-5a4a-bfd9-31b286de494e"),
            Name = "Từ Tân Định tới chùa Xá Lợi",
            Description = "Nhà thờ màu hồng, hồ nước giữa vòng xoay, bảo tàng về chiến tranh và ngôi chùa có tháp chuông 32 mét.",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-12-31T03:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-12-31T03:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("f32b2742-b465-5334-9100-2cb88226e837"),
            Name = "Từ Thảo Cầm Viên tới chùa Ngọc Hoàng",
            Description = "Thảo Cầm Viên, Bảo tàng Lịch sử ngay bên cạnh, rồi chùa Ngọc Hoàng.",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTimeOffset.Parse("2026-12-31T04:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-12-31T04:00:00Z")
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
            PoiId = Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30"),
            OrderIndex = 2
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("6e885a0f-7f5e-5873-9063-32bb355f783b"),
            OrderIndex = 3
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3"),
            OrderIndex = 4
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("97076944-e23c-593b-9465-879238695de6"),
            OrderIndex = 5
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97"),
            OrderIndex = 6
        },
        new()
        {
            TourId = Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501"),
            PoiId = Guid.Parse("68609aa7-15af-5aa8-9403-bb95b1778b4b"),
            OrderIndex = 7
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("91f6b815-2206-532a-8ccf-09a5bbc21843"),
            OrderIndex = 1
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("dacaea97-3acd-599f-8913-193a2acf6f30"),
            OrderIndex = 2
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("0cea2ae7-5258-579d-9000-04d0e5ac4468"),
            OrderIndex = 3
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("0d0c5121-1a7a-57cd-8e72-03dcb0350d64"),
            OrderIndex = 4
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("79a73bbb-3938-56cf-b796-d9be2a121cc4"),
            OrderIndex = 5
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("7cd3c30a-7e36-53a2-a3e3-12cc042264e3"),
            OrderIndex = 6
        },
        new()
        {
            TourId = Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2"),
            PoiId = Guid.Parse("c1f7f987-719a-5000-8cd0-2b2f991378ff"),
            OrderIndex = 7
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3"),
            OrderIndex = 1
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("3933356b-12be-5f20-81bc-773dd38408f1"),
            OrderIndex = 2
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("6e885a0f-7f5e-5873-9063-32bb355f783b"),
            OrderIndex = 3
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("94e395f5-92b3-5a2e-85c2-cd1fc7140366"),
            OrderIndex = 4
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("269136a0-1a33-5c6d-97ba-d62f633d8e63"),
            OrderIndex = 5
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("b263eb11-a1ac-5457-bb87-4c30597cd507"),
            OrderIndex = 6
        },
        new()
        {
            TourId = Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be"),
            PoiId = Guid.Parse("edc288ca-a186-5d0e-8d75-7bbe01bbe825"),
            OrderIndex = 7
        },
        .. Stops("54fb8951-1a45-531f-91d0-c3d9d1ef8f33",
            "6b73c26e-389f-5854-9058-e237a902bd7a",
            "c377114c-d00f-53b6-96ec-6f744326e078",
            "3933356b-12be-5f20-81bc-773dd38408f1",
            "4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3",
            "4ef3047a-0b7f-5747-afcb-b45894bc1dc3"),
        .. Stops("dd4c02b5-e4f0-5565-b8bb-27babaf9efde",
            "e85cdd6b-d177-5ad7-9702-0cb2ad31633b",
            "1bc2c333-fecc-5c8c-9b8a-818b2ab5d140",
            "c854d2ce-2a97-5ffb-a97b-26c6c3fba913"),
        .. Stops("6a2b9593-b19a-5a4a-bfd9-31b286de494e",
            "2d1b290b-5f20-5847-a970-45b071046a5d",
            "b14350c2-9d7a-59a0-badd-a8551735b4cc",
            "bf3b357d-ae29-583a-a46e-225bb863b27d",
            "7655b46e-588f-5bed-bd36-60519a6e4a39"),
        .. Stops("f32b2742-b465-5334-9100-2cb88226e837",
            "8c48941c-5dd9-55ab-a896-62de678c4967",
            "a406bbbb-c440-5f35-a6d9-af518425321e",
            "22d6e1db-38c1-5f3e-9541-1cdf679c0556")
    ];

    private static IEnumerable<TourPoiMapping> Stops(string tourId, params string[] poiIds) =>
        poiIds.Select((poiId, i) => new TourPoiMapping { TourId = Guid.Parse(tourId), PoiId = Guid.Parse(poiId), OrderIndex = i + 1 });
}
