namespace GeoGuide.Shared;

/// <summary>
/// The photos that ship with the app. Only real photos whose license, stated on the source page, allows reuse.
/// Old and recent photos of a place are cut to the same size with the building in the same spot.
/// </summary>
public static class PhotoCatalog
{
    private const string CcBy = "CC BY 2.0";
    private const string CcByUrl = "https://creativecommons.org/licenses/by/2.0/";
    private const string Cc0Url = "https://creativecommons.org/publicdomain/zero/1.0/";

    public static IReadOnlyList<CatalogEntry> All { get; } =
    [
        new(Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3")) // Nhà hát Thành phố
        {
            // Postmark of April 1910.
            Then = Postcard("theatre-then.jpg", 798, 542, "4153536624"),
            Now = Recent("theatre-now.jpg", 798, 542, "2011", "Jean-Pierre Dalbéra", "dalbera/6762444557"),
            TextVi = "Nhà hát khánh thành ngày 15 tháng 1 năm 1900. Mặt tiền từng bị làm lại trong những năm 1940; đợt trùng tu 1995–1998 phục hồi nhiều chi tiết ban đầu, trong đó có các tượng đá trắng ở lối vào.",
            TextEn = "The theatre opened on 15 January 1900. Its front was remodelled in the 1940s; the restoration of 1995–1998 brought back many original details, including the white stone statues at the entrance."
        },
        new(Guid.Parse("97076944-e23c-593b-9465-879238695de6")) // Bưu điện Trung tâm Sài Gòn
        {
            // Postmark of October 1911.
            Then = Postcard("post-then.jpg", 1024, 683, "4153537098"),
            Now = Recent("post-now.jpg", 1024, 683, "2016", "Paul Arps", "slapers/23645088374"),
            TextVi = "Vòm cửa, đồng hồ và hai dãy cửa sổ vẫn ở chỗ cũ. Trước cửa ngày xưa là xe kéo, và trên nóc phần giữa có một mái dốc nay không còn thấy từ góc này.",
            TextEn = "The arch, the clock and the two rows of windows are where they were. Rickshaws used to wait in front, and the middle part had a sloping roof that is not visible in the recent photo."
        },
        new(Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97")) // Nhà thờ Đức Bà
        {
            // Salles photographed Saigon in 1895 and 1896; the spires were added in 1895.
            Then = new("cathedral-then.jpg", 683, 1024, "Khoảng 1895", "About 1895", "André Salles, Gallica / BnF", "CC0",
                Cc0Url, "https://www.flickr.com/photos/ducnguyenvmr/52306223864/"),
            Now = Recent("cathedral-now.jpg", 683, 1024, "2011", "Jean-Pierre Dalbéra", "dalbera/6762153507"),
            TextVi = "Nhà thờ hoàn thành năm 1880, còn hai chóp nhọn được thêm vào năm 1895. Trong ảnh xưa, khoảng đất phía trước còn trống trải, chưa có vườn hoa.",
            TextEn = "The cathedral was completed in 1880, and the two spires were added in 1895. In the old photo the ground in front is still bare, without the flower garden."
        },
        new(Guid.Parse("68609aa7-15af-5aa8-9403-bb95b1778b4b")) // Dinh Độc Lập
        {
            // Postmark of December 1910.
            Then = Postcard("palace-then.jpg", 939, 538, "4153540042"),
            Now = Recent("palace-now.jpg", 939, 538, "2008", "tjabeljan", "jankruithof/2672362220"),
            TextVi = "Đây là hai tòa nhà khác nhau trên cùng một khu đất. Dinh cũ xây từ năm 1868 đến 1873, bị ném bom ngày 27 tháng 2 năm 1962 rồi phá bỏ để xây Dinh Độc Lập ngày nay.",
            TextEn = "These are two different buildings on the same ground. The old palace, built from 1868 to 1873, was bombed on 27 February 1962 and then pulled down to build today's Independence Palace."
        },
        new(Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30")) // Bảo tàng Thành phố Hồ Chí Minh
        {
            // No date on the card; it belongs to the same printed series as the one of the theatre.
            Then = Postcard("museum-then.jpg", 993, 495, "4153535530"),
            Now = Recent("museum-now.jpg", 993, 495, "2013", "-JvL-", "-jvl-/10277221514"),
            TextVi = "Tòa nhà hoàn thành năm 1890. Hãy nhìn lối vào: ảnh xưa có hai pho tượng đỡ mái, ảnh nay là một sảnh có ban công nhô ra.",
            TextEn = "The building was completed in 1890. Look at the entrance: two statues hold up the roof in the old photo, and a porch with a balcony stands there in the recent one."
        },
        new(Guid.Parse("6e885a0f-7f5e-5873-9063-32bb355f783b")) // Trụ sở Ủy ban nhân dân Thành phố
        {
            Then = Postcard("cityhall-then.jpg", 924, 564, "4152773811"),
            Now = Recent("cityhall-now.jpg", 924, 564, "2013", "Gary Todd", "101561334@N08/9996892994") with { License = "CC0", LicenseUrl = Cc0Url },
            TextVi = "Tòa nhà khánh thành năm 1909. Hãy tìm chỗ khác nhau: trong ảnh xưa, giữa mặt tiền chưa có nhóm tượng, và hai cánh nhà hai bên chỉ có một tầng. Bãi cỏ và chiếc xe bò phía trước nay là mặt đường.",
            TextEn = "The building opened in 1909. Spot the differences: in the old photo there is no group of statues in the middle of the front, and the wings on both sides have a single storey. The lawn and the ox cart have given way to a road."
        },
        new(Guid.Parse("3933356b-12be-5f20-81bc-773dd38408f1")) // Khách sạn Continental
        {
            // No date on the card, titled "La Rue Catinat".
            Then = Postcard("continental-then.jpg", 462, 466, "4153539066"),
            Now = Recent("continental-now.jpg", 462, 466, "2010", "Matt Stabile", "mattstabile/5094599681"),
            TextVi = "Khách sạn mở cửa từ năm 1880. Con đường bên trái ngày xưa là Catinat, nay là Đồng Khởi. Ảnh xưa có tấm bảng CONTINENTAL nhỏ ở góc nhà; ảnh nay, tên khách sạn chạy dài trên mái hiên.",
            TextEn = "The hotel has been open since 1880. The street on the left was Rue Catinat and is now Dong Khoi. The old photo has a small CONTINENTAL sign on the corner; in the recent one the name runs along the canopy."
        },
        new(Guid.Parse("94e395f5-92b3-5a2e-85c2-cd1fc7140366")) // Phố đi bộ Nguyễn Huệ
        {
            // The scan's owner names the photographer of the slide and gives the license.
            Then = Recent("nguyenhue-then.jpg", 708, 468, "1963", "C. E. Hablutzel, David Pirmann (scan)", "dpirmann/51854443786"),
            Now = Recent("nguyenhue-now.jpg", 708, 468, "2016", "Bex Walton", "bexwalton/26972497246"),
            TextVi = "Nơi này từng là một con kênh, được lấp vào năm 1886 và 1887. Năm 1963, giữa đường là thảm cỏ, xe hơi đậu hai bên. Từ năm 2015, đây là quảng trường cho người đi bộ.",
            TextEn = "This used to be a canal, filled in during 1886 and 1887. In 1963 there was a lawn in the middle and cars were parked on both sides. Since 2015 it has been a square for people on foot."
        },
        new(Guid.Parse("edc288ca-a186-5d0e-8d75-7bbe01bbe825")) // Bến Nhà Rồng
        {
            // Postmark of April 1908.
            Then = Postcard("nharong-then.jpg", 830, 351, "4153541286") with { YearVi = "Khoảng 1908", YearEn = "About 1908" },
            Now = Recent("nharong-now.jpg", 830, 351, "2011", "Wu Kachi", "wukachi/6276480467"),
            TextVi = "Tòa nhà xây trong hai năm 1862 và 1863. Mái ngói và hai tầng lầu vẫn nhận ra được sau hơn một trăm năm. Nét chữ trên nền trời là của người gửi tấm bưu thiếp này.",
            TextEn = "The house was built in 1862 and 1863. The tiled roof and the upper floors are still easy to recognise more than a hundred years later. The handwriting in the sky is by the person who sent this postcard."
        },
        new(Guid.Parse("b263eb11-a1ac-5457-bb87-4c30597cd507")) // Cầu Mống
        {
            // No date on the card; the years are an estimate.
            Then = Postcard("mongbridge-then.jpg", 1023, 501, "4152776975") with { YearVi = "Đầu thế kỷ 20", YearEn = "Early 1900s" },
            Now = Recent("mongbridge-now.jpg", 1023, 501, "2015", "Prince Roy", "princeroy/16083886429"),
            TextVi = "Cầu xây năm 1881 và 1882. Khi làm hầm sông Sài Gòn, cả cây cầu được tháo ra rồi lắp lại, nên dáng vòm vẫn như xưa. Trong ảnh xưa, ghe và bè đậu kín hai bên rạch.",
            TextEn = "The bridge was built in 1881 and 1882. When the tunnel under the Saigon River was made, it was taken apart and put back, so its arch looks as it did. In the old photo, boats and rafts line the creek."
        },
        new(Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01")) // Chợ Bến Thành
        {
            // No old photo with a known maker and license was found.
            Now = Recent("market-now.jpg", 1024, 685, "2008", "Riza Nugraha", "rnugraha/3095172663")
        }
    ];

    public static CatalogEntry? For(Guid poiId) => All.FirstOrDefault(entry => entry.PoiId == poiId);

    private static CatalogPhoto Postcard(string file, int width, int height, string flickrId) =>
        new(file, width, height, "Khoảng 1910", "About 1910", "Steph Punktitude (scan)", CcBy, CcByUrl, $"https://www.flickr.com/photos/punktitude/{flickrId}/");

    private static CatalogPhoto Recent(string file, int width, int height, string year, string author, string flickrPath) =>
        new(file, width, height, year, year, author, CcBy, CcByUrl, $"https://www.flickr.com/photos/{flickrPath}/");
}

/// <summary>The photos of one place; either can be missing.</summary>
public sealed record CatalogEntry(Guid PoiId)
{
    public CatalogPhoto? Then { get; init; }
    public CatalogPhoto? Now { get; init; }

    /// <summary>What to look for when comparing the two photos.</summary>
    public string TextVi { get; init; } = string.Empty;
    public string TextEn { get; init; } = string.Empty;
}

/// <param name="File">Name in Resources/Raw/photos of the app.</param>
/// <param name="SourceUrl">The page the photo was taken from, which states its license.</param>
public sealed record CatalogPhoto(
    string File, int Width, int Height, string YearVi, string YearEn, string Author, string License, string LicenseUrl, string SourceUrl);
