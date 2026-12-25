using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class PlaceLinkTests
{
    private static readonly Guid Id = Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01");

    [Theory]
    [InlineData("https://geoguide-cms.onrender.com/p/9f0bbf75a9fc4a9493a17c5ef0fc6a01")]
    [InlineData("https://other-server.example/p/9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01?lang=en")]
    [InlineData("geoguide://p/9f0bbf75a9fc4a9493a17c5ef0fc6a01")]
    public void A_place_code_is_recognized(string text) => Assert.Equal(Id, PlaceLink.Parse(text));

    [Fact]
    public void The_printed_address_is_recognized() =>
        Assert.Equal(Id, PlaceLink.Parse("https://server.example" + PlaceLink.PathFor(Id)));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("9f0bbf75a9fc4a9493a17c5ef0fc6a01")]
    [InlineData("https://example.com/")]
    [InlineData("https://example.com/p/abc")]
    [InlineData("https://example.com/x/9f0bbf75a9fc4a9493a17c5ef0fc6a01")]
    [InlineData("WIFI:S:cafe;T:WPA;P:secret;;")]
    public void Other_codes_are_not(string? text) => Assert.Null(PlaceLink.Parse(text));
}
