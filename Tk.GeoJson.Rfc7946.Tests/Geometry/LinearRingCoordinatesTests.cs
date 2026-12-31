using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Geometry;

public class LinearRingCoordinatesTests
{
    public static TheoryData<GeoJsonCoordinates[], string> LinearRingTestData { get; } =
    [
        new(
        [
            new GeoJsonCoordinates(0, 0),
            new GeoJsonCoordinates(1, 0),
            new GeoJsonCoordinates(1, 1),
            new GeoJsonCoordinates(0, 1),
            new GeoJsonCoordinates(0, 0)
        ],
        "[[0,0],[1,0],[1,1],[0,1],[0,0]]")
        {
            TestDisplayName = "Valid 2D Linear Ring"
        },
        new(
        [
            new GeoJsonCoordinates(0, 0, 1),
            new GeoJsonCoordinates(1, 0, 2),
            new GeoJsonCoordinates(1, 1, 3),
            new GeoJsonCoordinates(0, 1, 2),
            new GeoJsonCoordinates(0, 0, 1)
        ],
        "[[0,0,1],[1,0,2],[1,1,3],[0,1,2],[0,0,1]]")
        {
            TestDisplayName = "Valid 3D LinearRing"
        }
    ];

    [Theory]
    [MemberData(nameof(LinearRingTestData))]
    public void Serialization_WithValidLinearRing_ReturnsJsonString(GeoJsonCoordinates[] coords, string expected)
    {
        LinearRingCoordinates linearRing = new(coords);
        string result = JsonSerializer.Serialize(linearRing);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(LinearRingTestData))]
    public void Deserialization_WithValidLinearRing_ReturnsLinearRingCoordinates(GeoJsonCoordinates[] coords, string json)
    {
        LinearRingCoordinates expected = new(coords);
        LinearRingCoordinates? result = JsonSerializer.Deserialize<LinearRingCoordinates>(json);

        Assert.Equal<GeoJsonCoordinates>(expected, result);
    }

    [Theory]
    [InlineData("[[0,0],[0,1],[0,0]]", TestDisplayName = "Throws for invalid size")]
    [InlineData("[[0,0],[0,1],[0,2],[0,3]]", TestDisplayName = "Throws for non self closing coordinates")]
    public void Deserialize_WithInvalidLinearRing_ThrowsJsonException(string json)
    {
        string expectedMessage = "A valid linear ring must have at least 4 positions and the first and last positions must be equal.";
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            LinearRingCoordinates? linearRing = JsonSerializer.Deserialize<LinearRingCoordinates>(json);
            string value = linearRing == null ? "null" : $"[{string.Join(", ", linearRing)}]";
            TestContext.Current.TestOutputHelper?.WriteLine($"Value returned from deserialization: {value}");
        });

        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal(expectedMessage, ex.InnerException.Message);
    }
}
