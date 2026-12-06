using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Features;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests;

public class GeoJsonPolymorphismTests
{
    [Fact]
    public void GeoJsonObject_WithPoint_ReturnsJsonString()
    {
        using JsonDocument expectedJsonDoc = JsonDocument.Parse("""
            {
                "type": "Point",
                "coordinates": [43.4567, 65.1234]
            }
            """);

        GeoJsonCoordinate coord = new(43.4567, 65.1234);
        GeoJsonPoint point = new(coord);

        string? result = JsonSerializer.Serialize<GeoJsonObject>(point);
        TestContext.Current.TestOutputHelper?.WriteLine(result);

        using JsonDocument resultDoc = JsonDocument.Parse(result);

        Assert.True(JsonElement.DeepEquals(expectedJsonDoc.RootElement, resultDoc.RootElement));
    }

    [Fact]
    public void GeoJsonObject_WithFeature_ReturnsJsonString()
    {
        using JsonDocument expectedJsonDoc = JsonDocument.Parse("""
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

        GeoJsonCoordinate[] coordinates =
        [
            new GeoJsonCoordinate(0, 0, 0),
            new GeoJsonCoordinate(1, 0, 2)
        ];

        LineStringCoordinates lineString = new(coordinates);
        GeoJsonLineString lineStringGeo = new(lineString);

        TestProperties properties = new()
        {
            Id = 1,
            Value = "hello"
        };

        GeoJsonFeature<GeoJsonLineString, TestProperties> feature = new(lineStringGeo, properties);

        string? result = JsonSerializer.Serialize<GeoJsonObject>(feature);
        TestContext.Current.TestOutputHelper?.WriteLine(result);

        using JsonDocument resultJsonDoc = JsonDocument.Parse(result);

        Assert.True(JsonElement.DeepEquals(expectedJsonDoc.RootElement, resultJsonDoc.RootElement));
    }

    [Fact]
    public void GeoJsonObject_WithFeatureCollection_ReturnsJsonString()
    {
        using JsonDocument expectedJsonDoc = JsonDocument.Parse("""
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
                new GeoJsonCoordinate(0, 0),
                new GeoJsonCoordinate(1, 0),
                new GeoJsonCoordinate(1, 1),
                new GeoJsonCoordinate(0, 1),
                new GeoJsonCoordinate(0, 0)
        ]);

        PolygonCoordinates polygonCoords = new([linearRing]);
        GeoJsonPolygon polygon = new(polygonCoords);

        TestProperties polygonProperties = new()
        {
            Id = 12,
            Value = "hello world"
        };

        features.Add(new(polygon, polygonProperties, 12));

        GeoJsonMultiPoint multipoint = new([new GeoJsonCoordinate(3, 4), new GeoJsonCoordinate(5, 6)]);
        TestProperties multipointProperties = new()
        {
            Id = 13,
            Value = "new string"
        };

        features.Add(new(multipoint, multipointProperties, 13));
        GeoJsonFeatureCollection<GeoJsonGeometryObject, TestProperties> featureCollection = new(features);

        string result = JsonSerializer.Serialize<GeoJsonObject>(featureCollection);
        TestContext.Current.TestOutputHelper?.WriteLine(result);

        using JsonDocument resultJsonDoc = JsonDocument.Parse(result);

        Assert.True(JsonElement.DeepEquals(expectedJsonDoc.RootElement, resultJsonDoc.RootElement));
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