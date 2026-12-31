namespace GeoGuide.Shared;

/// <summary>
/// English names for visitors who chose English. Places and tours have one name on the server, in Vietnamese.
/// The names are the ones the English stories use. A shop keeps its own name.
/// </summary>
public static class EnglishNames
{
    private static readonly Dictionary<Guid, string> Places = new()
    {
        [Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01")] = "Ben Thanh Market",
        [Guid.Parse("91f6b815-2206-532a-8ccf-09a5bbc21843")] = "Vinh Khanh Food Street",
        [Guid.Parse("458a1a0e-b524-4e95-92f4-684e80ea7b97")] = "Notre-Dame Cathedral",
        [Guid.Parse("5807657e-240d-42cb-b6e8-b46fd35652ce")] = "Tao Dan Park",
        [Guid.Parse("a76542f8-e34f-45ee-96c9-0e3961c4ca30")] = "Museum of Ho Chi Minh City",
        [Guid.Parse("97076944-e23c-593b-9465-879238695de6")] = "Central Post Office",
        [Guid.Parse("68609aa7-15af-5aa8-9403-bb95b1778b4b")] = "Independence Palace",
        [Guid.Parse("98746c51-5519-5c15-9218-640a6dd9d6d3")] = "Saigon Opera House",
        [Guid.Parse("6e885a0f-7f5e-5873-9063-32bb355f783b")] = "City Hall",
        [Guid.Parse("94e395f5-92b3-5a2e-85c2-cd1fc7140366")] = "Nguyen Hue Walking Street",
        [Guid.Parse("3933356b-12be-5f20-81bc-773dd38408f1")] = "Hotel Continental",
        [Guid.Parse("5fd2bfe0-7ebb-584a-a93f-51f99711cfef")] = "Book Street",
        [Guid.Parse("269136a0-1a33-5c6d-97ba-d62f633d8e63")] = "Me Linh Square",
        [Guid.Parse("b14350c2-9d7a-59a0-badd-a8551735b4cc")] = "Turtle Lake",
        [Guid.Parse("bf3b357d-ae29-583a-a46e-225bb863b27d")] = "War Remnants Museum",
        [Guid.Parse("df4602d3-e78b-5782-9989-7790e997320b")] = "Museum of Fine Arts",
        [Guid.Parse("64a399fa-f9e3-595e-93df-4779068cba44")] = "Mariamman Temple",
        [Guid.Parse("b263eb11-a1ac-5457-bb87-4c30597cd507")] = "Mong Bridge",
        [Guid.Parse("edc288ca-a186-5d0e-8d75-7bbe01bbe825")] = "Nha Rong, the Dragon House",
        [Guid.Parse("a406bbbb-c440-5f35-a6d9-af518425321e")] = "Museum of History",
        [Guid.Parse("8c48941c-5dd9-55ab-a896-62de678c4967")] = "Zoo and Botanical Gardens",
        [Guid.Parse("22d6e1db-38c1-5f3e-9541-1cdf679c0556")] = "Jade Emperor Pagoda",
        [Guid.Parse("2d1b290b-5f20-5847-a970-45b071046a5d")] = "Tan Dinh Church",
        [Guid.Parse("3a8003f7-ba71-5fdb-87f8-72583d1a0080")] = "Huyen Sy Church",
        [Guid.Parse("e85cdd6b-d177-5ad7-9702-0cb2ad31633b")] = "Thien Hau Temple",
        [Guid.Parse("c854d2ce-2a97-5ffb-a97b-26c6c3fba913")] = "Binh Tay Market",
        [Guid.Parse("6b73c26e-389f-5854-9058-e237a902bd7a")] = "22 Ly Tu Trong Street",
        [Guid.Parse("c377114c-d00f-53b6-96ec-6f744326e078")] = "Rex Hotel",
        [Guid.Parse("4db25b09-55a1-5a4c-9e8c-0eb73ff8d4f3")] = "Caravelle Hotel",
        [Guid.Parse("4ef3047a-0b7f-5747-afcb-b45894bc1dc3")] = "Hotel Majestic",
        [Guid.Parse("7655b46e-588f-5bed-bd36-60519a6e4a39")] = "Xa Loi Pagoda",
        [Guid.Parse("1bc2c333-fecc-5c8c-9b8a-818b2ab5d140")] = "Cha Tam Church",
        [Guid.Parse("24bf0501-14e7-5092-91f8-4af9648bea4e")] = "Lang Ong Ba Chieu"
    };

    private static readonly Dictionary<Guid, (string Name, string Description)> Tours = new()
    {
        [Guid.Parse("a91b4ac0-0b3d-425f-8cd7-6b7f7ec6d501")] = (
            "The heart of Saigon",
            "Seven famous places in the centre, in one line from Ben Thanh Market to the Independence Palace, without going back."),
        [Guid.Parse("d5a4a947-56fc-4671-a10f-d3cad0bdb8a2")] = (
            "Vinh Khanh Food Street",
            "An evening food walk around Vinh Khanh Street."),
        [Guid.Parse("8fc8fa9c-b1d9-5972-b1d1-dd6031f855be")] = (
            "From the old canal to the harbour",
            "From the Opera House, along the street that used to be a canal, to the river and Nha Rong."),
        [Guid.Parse("54fb8951-1a45-531f-91d0-c3d9d1ef8f33")] = (
            "Reporters and old hotels",
            "From the roof in the famous helicopter photo of 1975, past the hotels where reporters used to meet, and down Dong Khoi Street to the river."),
        [Guid.Parse("dd4c02b5-e4f0-5565-b8bb-27babaf9efde")] = (
            "A walk through Cho Lon",
            "From the Thien Hau Temple past the Cha Tam Church to Binh Tay Market, three places in Saigon's Chinatown."),
        [Guid.Parse("6a2b9593-b19a-5a4a-bfd9-31b286de494e")] = (
            "From Tan Dinh to Xa Loi Pagoda",
            "A pink church, a lake inside a roundabout, the war museum and a pagoda with a 32-metre bell tower."),
        [Guid.Parse("f32b2742-b465-5334-9100-2cb88226e837")] = (
            "From the Zoo to the Jade Emperor Pagoda",
            "The Zoo and Botanical Gardens, the History Museum next to it, and then the Jade Emperor Pagoda.")
    };

    private static readonly Dictionary<string, string> Categories = new(StringComparer.CurrentCultureIgnoreCase)
    {
        ["Tham quan"] = "Sight",
        ["Ẩm thực"] = "Food",
        ["Công viên"] = "Park",
        ["Bảo tàng"] = "Museum",
        ["Ốc và hải sản"] = "Snails and seafood",
        ["Món bún"] = "Rice noodles",
        ["Đền chùa"] = "Temple",
        ["Nhà thờ"] = "Church"
    };

    /// <summary>Every place with a name of its own in English.</summary>
    public static IReadOnlyCollection<Guid> PlaceIds => Places.Keys;

    public static IReadOnlyCollection<Guid> TourIds => Tours.Keys;

    /// <summary>The same place with its English name; the Vietnamese one, which is on the street signs, is kept beside it.</summary>
    public static PoiDto Of(PoiDto poi) =>
        Places.TryGetValue(poi.Id, out var name) ? poi with { Name = name, LocalName = poi.Name } : poi;

    public static TourDto Of(TourDto tour) =>
        Tours.TryGetValue(tour.Id, out var text) ? tour with { Name = text.Name, Description = text.Description } : tour;

    /// <summary>The label itself when it has no translation.</summary>
    public static string OfCategory(string label) => Categories.GetValueOrDefault(label, label);
}
