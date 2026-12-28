using SkiaSharp;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>Chooses the picture of each stamp. Well-known places have their own; the others get one that suits their category.</summary>
public static class StampPictures
{
    private const string Market = "M50 4L62 16V20H60V44H92L98 58H2L8 44H40V20H38V16ZM50 22A8 8 0 1 0 50 38A8 8 0 1 0 50 22ZM49 25H51V30H55V32H49ZM6 62H94V94H64V80A14 14 0 0 0 36 80V94H6ZM14 70V84H28V70ZM72 70V84H86V70Z";
    private const string Cathedral = "M28 2H30V6H33V8H30V12L38 34V94H20V34L28 12V8H25V6H28ZM70 2H72V6H75V8H72V12L80 34V94H62V34L70 12V8H67V6H70ZM26 40V54H32V40ZM68 40V54H74V40ZM41 50L50 38L59 50V94H56V80A6 6 0 0 0 44 80V94H41ZM50 52A6 6 0 1 0 50 64A6 6 0 1 0 50 52ZM26 62V76H32V62ZM68 62V76H74V62Z";
    private const string PostOffice = "M36 30V22A14 14 0 0 1 64 22V30H96V38H4V30ZM50 14A7 7 0 1 0 50 28A7 7 0 1 0 50 14ZM8 42H92V94H62V72A12 12 0 0 0 38 72V94H8ZM14 56V84H20V56A3 3 0 0 0 14 56ZM25 56V84H31V56A3 3 0 0 0 25 56ZM69 56V84H75V56A3 3 0 0 0 69 56ZM80 56V84H86V56A3 3 0 0 0 80 56Z";
    private const string Palace = "M49 2H51V6L62 10L51 14V20H70V28H30V20H49ZM6 32H94V40H6ZM10 44H16V66H10ZM20 44H26V66H20ZM30 44H36V66H30ZM40 44H46V66H40ZM54 44H60V66H54ZM64 44H70V66H64ZM74 44H80V66H74ZM84 44H90V66H84ZM6 70H94V76H6ZM12 80H20V94H12ZM28 80H36V94H28ZM42 80H58V94H42ZM64 80H72V94H64ZM80 80H88V94H80Z";
    private const string Theatre = "M50 6A40 40 0 0 1 90 46V48H96V56H4V48H10V46A40 40 0 0 1 50 6ZM50 18A28 28 0 0 0 22 46V48H32A18 18 0 0 1 68 48H78V46A28 28 0 0 0 50 18ZM10 60H24V90H10ZM30 60H36V90H30ZM42 60H58V90H42ZM64 60H70V90H64ZM76 60H90V90H76ZM4 92H96V97H4Z";
    private const string Museum = "M50 8L92 30V36H8V30ZM50 17A6 6 0 1 0 50 29A6 6 0 1 0 50 17ZM12 40H22V80H12ZM30 40H40V80H30ZM60 40H70V80H60ZM78 40H88V80H78ZM45 52H55V80H45ZM8 83H92V88H8ZM4 90H96V96H4Z";
    private const string Tree = "M50 4C64 4 72 14 71 24C84 24 92 34 90 45C88 57 76 62 66 59C62 64 57 65 54 64V90H72V95H28V90H46V64C42 65 37 64 34 59C24 62 12 57 10 45C8 34 16 24 29 24C28 14 36 4 50 4Z";
    private const string Snail = "M58 14A32 32 0 0 1 82 68C88 66 92 58 90 48L82 32L87 30L92 40L94 28L99 29L97 50C98 72 88 86 70 88H6C6 80 14 77 28 76A32 32 0 0 1 58 14ZM58 23A23 23 0 1 0 58 69A19 19 0 0 0 58 31A15 15 0 0 0 58 61A11 11 0 0 0 58 39A7 7 0 0 0 58 53V47A1 1 0 0 1 58 45A5 5 0 0 1 58 55A9 9 0 0 1 58 37A13 13 0 0 1 58 63A17 17 0 0 1 58 29A21 21 0 0 1 58 71A25 25 0 0 1 58 21Z";
    private const string Bowl = "M34 6C42 14 26 20 34 32H29C20 20 36 14 29 6ZM52 6C60 14 44 20 52 32H47C38 20 54 14 47 6ZM70 6C78 14 62 20 70 32H65C56 20 72 14 65 6ZM6 40H94C94 62 82 78 66 84V92H34V84C18 78 6 62 6 40ZM16 48C18 58 24 66 32 71L35 67C29 62 25 56 24 48Z";
    private const string Star = "M50 4L63 36L97 39L71 61L79 95L50 77L21 95L29 61L3 39L37 36Z";

    private static readonly SKColor Brick = SKColor.Parse("#B3261E");
    private static readonly SKColor Navy = SKColor.Parse("#1D3F8A");
    private static readonly SKColor Green = SKColor.Parse("#1B6B45");
    private static readonly SKColor Purple = SKColor.Parse("#6A2C91");
    private static readonly SKColor Teal = SKColor.Parse("#0B6E7D");
    private static readonly SKColor Brown = SKColor.Parse("#8A4B08");
    private static readonly SKColor[] Inks = [Brick, Navy, Green, Purple, Teal, Brown];

    // The places in GeoGuide.Cms/Data/Seed/PoiSeedData.cs that are easy to recognize.
    private static readonly Dictionary<Guid, (string Picture, SKColor Ink)> Landmarks = new()
    {
        [Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01")] = (Market, Brown),
        [Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97")] = (Cathedral, Brick),
        [Guid.Parse("97076944-e23c-593b-9465-879238695de6")] = (PostOffice, Navy),
        [Guid.Parse("68609aa7-15af-5aa8-9403-bb95b1778b4b")] = (Palace, Green),
        [Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3")] = (Theatre, Purple),
        [Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30")] = (Museum, Teal)
    };

    private static readonly (string Word, string Picture)[] Categories =
    [
        ("ốc", Snail), ("hải sản", Snail),
        ("công viên", Tree),
        ("bảo tàng", Museum),
        ("nhà thờ", Cathedral),
        ("chợ", Market),
        ("quán", Bowl), ("món", Bowl), ("ẩm thực", Bowl), ("ăn", Bowl), ("cà phê", Bowl)
    ];

    /// <summary>The landmarks in the order they stand on the first screen: the back row, then the front row.</summary>
    public static IReadOnlyList<StampArt> Skyline { get; } =
    [
        new("", Theatre, Purple, StampEdge.Circle), new("", Cathedral, Brick, StampEdge.Circle), new("", Palace, Green, StampEdge.Circle),
        new("", PostOffice, Navy, StampEdge.Circle), new("", Market, Brown, StampEdge.Circle), new("", Museum, Teal, StampEdge.Circle)
    ];

    /// <param name="category">Empty when the place is no longer on the server.</param>
    public static StampArt For(Guid poiId, string name, string category)
    {
        var seed = StampPainter.Seed(poiId.ToString());
        var edge = (StampEdge)(seed % 3);
        if (Landmarks.TryGetValue(poiId, out var landmark))
        {
            return new StampArt(name, landmark.Picture, landmark.Ink, edge);
        }

        var picture = Categories.FirstOrDefault(c => category.Contains(c.Word, StringComparison.CurrentCultureIgnoreCase)).Picture ?? Star;
        return new StampArt(name, picture, Inks[seed / 3 % Inks.Length], edge);
    }
}
