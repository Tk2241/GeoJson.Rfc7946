using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Geometry;

public class LineStringTests
{
    public static TheoryData<string, GeoJsonCoordinate[]> DeserializationTestData { get; } =
    [
        new TheoryDataRow<string, GeoJsonCoordinate[]>(@"{""type"":""LineString"",""coordinates"":[[0,0],[1,0],[2,0]]}",
        [
            new GeoJsonCoordinate(0,0),
            new GeoJsonCoordinate(1,0),
            new GeoJsonCoordinate(2, 0)
        ])
        {
            TestDisplayName = "Valid with 2D coordinates."
        },
        new TheoryDataRow<string, GeoJsonCoordinate[]>(@"{""type"":""LineString"",""coordinates"":[[0,0,0],[1,0,1],[2,1,1]]}",
        [
            new GeoJsonCoordinate(0, 0, 0),
            new GeoJsonCoordinate(1, 0, 1),
            new GeoJsonCoordinate(2, 1, 1)
        ])
        {
            TestDisplayName = "Valid with 2D coordinates."
        }
    ];

    public static TheoryData<GeoJsonCoordinate[], string> SerializationTestData { get; } = 
    [
        new TheoryDataRow<GeoJsonCoordinate[], string>( [
            new GeoJsonCoordinate(0,0),
            new GeoJsonCoordinate(1,0),
            new GeoJsonCoordinate(2, 0)
        ], @"{""type"":""LineString"",""coordinates"":[[0,0],[1,0],[2,0]]}"),
        new TheoryDataRow<GeoJsonCoordinate[], string>([
            new GeoJsonCoordinate(0, 0, 0),
            new GeoJsonCoordinate(1, 0, 1),
            new GeoJsonCoordinate(2, 1, 1)
        ], @"{""type"":""LineString"",""coordinates"":[[0,0,0],[1,0,1],[2,1,1]]}")
    ];

    [Theory]
    [MemberData(nameof(DeserializationTestData))]
    public void Deserialize_WithValidCoords_ReturnsGeoJsonLineString(string json, GeoJsonCoordinate[] expectedCoords)
    {
        LineStringCoordinates lineStringCoords = new(expectedCoords);
        GeoJsonLineString expected = new(lineStringCoords);

        GeoJsonLineString? lineString = JsonSerializer.Deserialize<GeoJsonLineString>(json);
        
        Assert.NotNull(lineString);
        Assert.Equivalent(expected, lineString);
    }

    [Theory]
    [MemberData(nameof(SerializationTestData))]
    public void Serialize_WithValidLineString_ReturnsJsonString(GeoJsonCoordinate[] coordinates, string expected)
    {
        LineStringCoordinates lineString = new(coordinates);
        GeoJsonLineString geoJson = new(lineString);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(geoJson);
        using JsonDocument expectedJson = JsonDocument.Parse(expected);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Theory]
    [InlineData(@"{""type"":""LineString"",""coordinates"":[]}")]
    [InlineData(@"{""type"":""LineString"",""coordinates"":[[0,0]]}")]
    public void Deerialize_WithInvalidLineStringCoordinates_ThrowsArgumentException(string json)
    {
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            GeoJsonLineString? lineString = JsonSerializer.Deserialize<GeoJsonLineString>(json);

            ITestOutputHelper? contextOutput = TestContext.Current.TestOutputHelper;
            contextOutput?.WriteLine($"Linestring deserialization value: {(lineString == null ? "null" : string.Join(", ", lineString.Coordinates))}.");
        });

        Assert.IsType<ArgumentException>(ex.InnerException);
    }
}
