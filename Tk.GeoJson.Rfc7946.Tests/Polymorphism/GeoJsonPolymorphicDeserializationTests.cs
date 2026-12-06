using System.Text.Json;
using Tk.GeoJson.Rfc7946.Features;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Polymorphism;

public class GeoJsonPolymorphicDeserializationTests
{
    [Fact]
    public void GeoJsonObject_WithPointJson_ReturnsGeoJsonPoint()
    {
        string json = """
            {
                "type": "Point",
                "geometry": [12.21, 34.564]
            }
            """;

        GeoJsonObject? geoJson = JsonSerializer.Deserialize<GeoJsonObject>(json);

        Assert.NotNull(geoJson);
        Assert.IsType<GeoJsonPoint>(geoJson);
    }

    [Fact]
    public void GeoJsonObject_WithFeatureJson_ReturnsGeoJsonFeature()
    {
        string json = """
            {
                "type": "Feature",
                "id": "some id",
                "geometry": {
                    "type": "MultiLineString",
                    "coordinates": [
                        [
                            [0, 0],
                            [1, 0]
                        ],
                        [
                            [4, 7],
                            [3, 7],
                            [2, 5]
                        ]
                    ]
                },
                "properties": {
                    "testProp1": true,
                    "testProp2": 12,
                    "testProp3": "some text"
                }
            }
            """;

        GeoJsonObject? geoJson = JsonSerializer.Deserialize<GeoJsonObject>(json);

        Assert.NotNull(geoJson);
        Assert.IsType<GeoJsonFeature>(geoJson);
    }

    [Fact]
    public void GeoJsonObject_WithInvalidType_ThrowsJsonException()
    {
        string json = """
            {
                "type": "InvalidType",
                "coordinates": [1, 9]
            }
            """;

        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            GeoJsonObject? geoJson = JsonSerializer.Deserialize<GeoJsonObject>(json);
            TestContext.Current.TestOutputHelper?.WriteLine($"Type returned from deserialization: {geoJson?.GetType().Name}, Value: {geoJson}");
        });

        Assert.Equal("Invalid GeoJSON type: InvalidType", ex.Message);
    }

    [Fact]
    public void GeoJsonObject_WithMissingTypeProperty_ThrowsJsonException()
    {
        string json = """
            {
                "coordinates": [1, 7]
            }
            """;

        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            GeoJsonObject? geoJson = JsonSerializer.Deserialize<GeoJsonObject>(json);
            TestContext.Current.TestOutputHelper?.WriteLine($"Type returned from deserialization: {geoJson?.GetType().Name}, Value: {geoJson}");
        });

        Assert.Equal("Missing 'type' property in GeoJSON object.", ex.Message);
    }
}
