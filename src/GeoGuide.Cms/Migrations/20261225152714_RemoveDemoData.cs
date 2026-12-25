using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoGuide.Cms.Migrations
{
    /// <summary>
    /// Deletes the made-up shops that RealVinhKhanhPlaces only hid, with their listening history, the demo sellers
    /// and their accounts, and the stock pictures. Written by hand instead of the generated statements, so that a
    /// place an admin has renamed or moved, or a picture an admin has chosen, is left alone.
    /// </summary>
    public partial class RemoveDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM pois
                USING (VALUES
                    ('347dca58-717a-44cc-a470-0d12d2f039d1'::uuid, 'Ốc Vĩnh Khánh 198', 10.7599, 106.6813),
                    ('15fc7351-ee99-461d-8c56-8f7e181b5ee1'::uuid, 'Bò Lá Lốt Cô Lan', 10.7604, 106.6818),
                    ('f2ff8acf-f2ab-43b5-b967-1ac32b8c9a13'::uuid, 'Trà Chanh Sinh Viên 99', 10.7608, 106.6808),
                    ('ba80c3f5-fbbf-4586-b70c-55f70b2787de'::uuid, 'Nướng Dạ Tối 24h', 10.7595, 106.6804),
                    ('a4134f4e-0e41-447d-b791-403743213e0d'::uuid, 'Cháo Sườn Đêm Phú Định', 10.7613, 106.6812),
                    ('daeb6942-24d9-4d7e-89ec-b4836afefdae'::uuid, 'Bánh Tráng Nướng KTX', 10.7601, 106.6799),
                    ('c2bfa8d1-331d-4a6d-809f-01c1b248699c'::uuid, 'Bún Thái Hải Sản Cô Mây', 10.7610, 106.6822),
                    ('31ab5dfa-4db0-4f37-b280-d82d01f5c34c'::uuid, 'Kem Cuộn Đêm Sài Gòn', 10.7592, 106.6819),
                    ('99d5b24a-8ef9-48cf-ad63-c4b5107f8b25'::uuid, 'Phá Lấu Hẻm 99', 10.7615, 106.6803),
                    ('6aa7b67f-5bf0-4efd-8d20-c4c2648c63d8'::uuid, 'Mì Trộn Phố Đêm', 10.7606, 106.6828)
                ) AS sample (id, name, latitude, longitude)
                WHERE pois.id = sample.id AND pois.name = sample.name
                    AND pois.latitude = sample.latitude AND pois.longitude = sample.longitude;

                UPDATE pois SET image_url = NULL WHERE image_url IN (
                    'https://images.unsplash.com/photo-1555921015-5532091f6026',
                    'https://images.unsplash.com/photo-1583417267826-aebc4d1542e1',
                    'https://images.unsplash.com/photo-1506744038136-46273834b3fb',
                    'https://images.unsplash.com/photo-1518998053901-5348d3961a04');
                UPDATE tours SET thumbnail_url = '' WHERE thumbnail_url LIKE 'https://example.com/%';

                DELETE FROM cms_users
                WHERE "NormalizedEmail" IN ('TENANT-DEMO@GEOGUIDE.LOCAL', 'TENANT-VINHKHANH@GEOGUIDE.LOCAL');
                DELETE FROM poi_tenants
                WHERE id IN ('6eb3f509-c1a5-4d8d-9bb4-e307db6d0a75', 'f57c20b5-e865-40fb-bdbe-6fbf1a6fe6d0')
                    AND NOT EXISTS (SELECT 1 FROM cms_users WHERE cms_users.tenant_id = poi_tenants.id);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The demo data is gone on purpose.
        }
    }
}
