using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Features;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Polymorphism;

public class GeoJsonPolymorphicSerializationTests
{
    [Fact]
    public void GeoJsonObject_WithPoint_ReturnsJsonString()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "Point",
                "coordinates": [43.4567, 65.1234]
            }
            """);

        GeoJsonCoordinates coord = new(43.4567, 65.1234);
        GeoJsonPoint point = new(coord);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument<GeoJsonObject>(point);
        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void GeoJsonObject_WithFeature_ReturnsJsonString()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "Feature",
                "geometry": {
                    "type": "LineString",
                    "coordinates": [
                        [0, 0, 0],
                        [1, 0, 2]
                      ]
                 },
                 "properties": {
                    "id": 1,
                    "value": "hello"
                 }
            }
            """);

        LineStringCoordinates lineString = new([
            new GeoJsonCoordinates(0, 0, 0),
            new GeoJsonCoordinates(1, 0, 2)
        ]);

        GeoJsonLineString lineStringGeo = new(lineString);

        TestProperties properties = new()
        {
            Id = 1,
            Value = "hello"
        };

        GeoJsonFeature<GeoJsonLineString, TestProperties> feature = new(lineStringGeo, properties);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument<GeoJsonObject>(feature);
        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void GeoJsonObject_WithFeatureCollection_ReturnsJsonString()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "FeatureCollection",
                "features": [
                    {
                        "type": "Feature",
                        "id": 12,
                        "geometry": {
                            "type": "Polygon",
                            "coordinates": [
                                [
                                    [0, 0],
                                    [1, 0],
                                    [1, 1],
                                    [0, 1],
                                    [0, 0]
                                ]
                            ]
                        },
                        "properties": {
                            "id": 12,
                            "value": "hello world"
                        }
                    },
                    {
                        "type": "Feature",
                        "id": 13,
                        "geometry": {
                            "type": "MultiPoint",
                            "coordinates": [
                                [3, 4],
                                [5, 6]
                            ]
                        },
                        "properties": {
                            "id": 13,
                            "value": "new string"
                        }
                    }
                ]
            }
            """);

        List<GeoJsonFeature<GeoJsonGeometryObject, TestProperties>> features = [];

        LinearRingCoordinates linearRing = new([
                new GeoJsonCoordinates(0, 0),
                new GeoJsonCoordinates(1, 0),
                new GeoJsonCoordinates(1, 1),
                new GeoJsonCoordinates(0, 1),
                new GeoJsonCoordinates(0, 0)
        ]);

        PolygonCoordinates polygonCoords = new([linearRing]);
        GeoJsonPolygon polygon = new(polygonCoords);

        TestProperties polygonProperties = new()
        {
            Id = 12,
            Value = "hello world"
        };

        features.Add(new(polygon, polygonProperties, 12));

        GeoJsonMultiPoint multipoint = new([new GeoJsonCoordinates(3, 4), new GeoJsonCoordinates(5, 6)]);
        TestProperties multipointProperties = new()
        {
            Id = 13,
            Value = "new string"
        };

        features.Add(new(multipoint, multipointProperties, 13));
        GeoJsonFeatureCollection<GeoJsonGeometryObject, TestProperties> featureCollection = new(features);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument<GeoJsonObject>(featureCollection);
        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void GeoJsonObject_WithInvalidExtension_ThrowsNotSupportedException()
    {
        string expectedMessage = $"The GeoJSON type '{nameof(TestGeoJson)}' is not supported for serialization.";
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
        {
            TestGeoJson test = new(new BoundingBox(0, 0, 1, 1));
            string json = JsonSerializer.Serialize<GeoJsonObject>(test);

            TestContext.Current.TestOutputHelper?.WriteLine(json);
        });

        Assert.Equal(expectedMessage, ex.InnerException?.Message);
    }
}

[JsonNamingPolicy(JsonKnownNamingPolicy.CamelCase)]
public class TestProperties
{
    public int Id { get; set; }
    public string? Value { get; set; }
}

public class TestGeoJson : GeoJsonObject
{
    public TestGeoJson(BoundingBox? bbox) : base(bbox)
    {
    }

    public override GeoJsonObjectTypes Type => GeoJsonObjectTypes.Point;
}