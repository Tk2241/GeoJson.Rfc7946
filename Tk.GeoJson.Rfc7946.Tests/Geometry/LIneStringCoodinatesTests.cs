using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Geometry;

public class LIneStringCoodinatesTests
{
    public static TheoryData<GeoJsonCoordinates[], string> LineStringTestData { get; } = 
    [
        new([new GeoJsonCoordinates(12.3232, 13.2143), new GeoJsonCoordinates(13.1233, 14.5678)], "[[12.3232,13.2143],[13.1233,14.5678]]")
        {
            TestDisplayName = "Valid 2D LineString"
        },
        new([new GeoJsonCoordinates(12.3232, 13.2143, 1233), new GeoJsonCoordinates(13.1233, 14.5678, 1243)], "[[12.3232,13.2143,1233],[13.1233,14.5678,1243]]")
        {
            TestDisplayName = "Valid 3D LineString"
        }
    ];

    [Theory]
    [MemberData(nameof(LineStringTestData))]
    public void Serialization_WithValidLineString_ReturnsLineStringCoordinatesArray(GeoJsonCoordinates[] coordinates, string expected)
    {
        LineStringCoordinates lineString = new(coordinates);
        string result = JsonSerializer.Serialize(lineString);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(LineStringTestData))]
    public void Deserialization_WithValidLineString_ReturnsLineStringCoordinates(GeoJsonCoordinates[] expected, string json)
    {
        LineStringCoordinates expectedLineString = new(expected);
        LineStringCoordinates? result = JsonSerializer.Deserialize<LineStringCoordinates>(json);

        Assert.Equal<GeoJsonCoordinates>(expectedLineString, result);
    }

    [Fact]
    public void Deserialization_WithInvalidLineString_ThrowsJsonException()
    {
        string expectedMessage = "A valid LineString must conatin at least 2 positions.";
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            string json = "[[1,1]]";
            LineStringCoordinates? result = JsonSerializer.Deserialize<LineStringCoordinates>(json);

            string values = result == null ? "null" : $"[{string.Join(", ", result)}]";
            TestContext.Current.TestOutputHelper?.WriteLine($"Value returned on deserialization: {values}.");
        });

        Assert.IsType<ArgumentException>(ex.InnerException);
        Assert.Equal(expectedMessage, ex.InnerException.Message);
    }
}
