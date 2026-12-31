using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Polymorphism;

public class GeoJsonGeometrySerializationTests
{
    [Fact]
    public void Serialization_WithGeoJsonPoint_ReturnsPointGeoJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "Point",
                "coordinates": [12.2345, 123.312]
            }
            """);

        GeoJsonCoordinates coord = new(12.2345, 123.312);
        GeoJsonGeometryObject point = new GeoJsonPoint(coord);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(point);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonMultiPoint_ReturnsMultiPointJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "MultiPoint",
                "coordinates": [
                    [1, 1],
                    [43, 23],
                    [-12, -94]
                ]
            }
            """);

        GeoJsonCoordinates[] coords =
        [
            new GeoJsonCoordinates(1, 1),
            new GeoJsonCoordinates(43, 23),
            new GeoJsonCoordinates(-12, -94)
        ];

        GeoJsonGeometryObject multiPoint = new GeoJsonMultiPoint(coords);
        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(multiPoint);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonLineString_ReturnsLineStringJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "LineString",
                "coordinates": [
                    [1, 1],
                    [2, 1],
                    [3, 1]
                ]
            }
            """);

        LineStringCoordinates coords = new([
            new GeoJsonCoordinates(1, 1),
            new GeoJsonCoordinates(2, 1),
            new GeoJsonCoordinates(3, 1)
        ]);

        GeoJsonGeometryObject lineString = new GeoJsonLineString(coords);
        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(lineString);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonMultiLineString_ReturnsMultiLineStringJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "MultiLineString",
                "coordinates": [
                    [
                        [0, 0],
                        [0, 1],
                        [0, 2]
                    ],
                    [
                        [1, 1],
                        [2, 2],
                        [3, 3]
                    ]
                ]
            }
            """);

        LineStringCoordinates[] coords =
        [
            new LineStringCoordinates([
                new GeoJsonCoordinates(0, 0),
                new GeoJsonCoordinates(0, 1),
                new GeoJsonCoordinates(0, 2),
            ]),
            new LineStringCoordinates([
                new GeoJsonCoordinates(1, 1),
                new GeoJsonCoordinates(2, 2),
                new GeoJsonCoordinates(3, 3)
            ]),
        ];

        GeoJsonGeometryObject multiLineString = new GeoJsonMultiLineString(coords);
        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(multiLineString);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonPolygon_ReturnsPolygonJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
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
            }
            """);

        PolygonCoordinates coords = new([
                new LinearRingCoordinates([
                    new GeoJsonCoordinates(0, 0),
                    new GeoJsonCoordinates(1, 0),
                    new GeoJsonCoordinates(1, 1),
                    new GeoJsonCoordinates(0, 1),
                    new GeoJsonCoordinates(0, 0)
                ])
            ]);

        GeoJsonGeometryObject polygon = new GeoJsonPolygon(coords);
        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(polygon);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonMultiPolygon_ReturnsMultiPolygonJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "MultiPolygon",
                "coordinates": [
                    [
                        [
                            [3, 0],
                            [6, 0],
                            [6, 3],
                            [3, 3],
                            [3, 0]
                        ],
                        [
                            [4, 1],
                            [4, 2],
                            [5, 2],
                            [5, 1],
                            [4, 1]
                        ]
                    ],
                    [
                        [
                            [0, 0],
                            [1, 0],
                            [1, 1],
                            [0, 1],
                            [0, 0]
                        ]
                    ]
                ]
            }
            """);

        PolygonCoordinates[] coords =
        [
            new PolygonCoordinates([
                new LinearRingCoordinates([
                    new GeoJsonCoordinates(3, 0),
                    new GeoJsonCoordinates(6, 0),
                    new GeoJsonCoordinates(6, 3),
                    new GeoJsonCoordinates(3, 3),
                    new GeoJsonCoordinates(3, 0)
                ]),
                new LinearRingCoordinates([
                    new GeoJsonCoordinates(4, 1),
                    new GeoJsonCoordinates(4, 2),
                    new GeoJsonCoordinates(5, 2),
                    new GeoJsonCoordinates(5, 1),
                    new GeoJsonCoordinates(4, 1)
                ])
            ]),
            new PolygonCoordinates([
                new LinearRingCoordinates([
                    new GeoJsonCoordinates(0, 0),
                    new GeoJsonCoordinates(1, 0),
                    new GeoJsonCoordinates(1, 1),
                    new GeoJsonCoordinates(0, 1),
                    new GeoJsonCoordinates(0, 0)
                ])
            ])
        ];

        GeoJsonGeometryObject multiPolygon = new GeoJsonMultiPolygon(coords);
        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(multiPolygon);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }

    [Fact]
    public void Serialization_WithGeoJsonGeometryCollection_ReturnsGeometryCollectionJson()
    {
        using JsonDocument expectedJson = JsonDocument.Parse("""
            {
                "type": "GeometryCollection",
                "geometries": [
                    {
                        "type": "Point",
                        "coordinates": [12, 23]
                    },
                    {
                        "type": "LineString",
                        "coordinates": [
                            [12, 32],
                            [12, 40]
                        ]
                    }
                ]
            }
            """);

        GeoJsonCoordinates pointCoord = new(12, 23);
        GeoJsonPoint point = new(pointCoord);

        LineStringCoordinates lineStringCoords = new([
            new GeoJsonCoordinates(12, 32),
            new GeoJsonCoordinates(12, 40)
        ]);

        GeoJsonLineString lineString = new(lineStringCoords);
        GeoJsonGeometryObject geometryCollection = new GeoJsonGeometryCollection([point, lineString]);

        using JsonDocument resultJson = JsonSerializer.SerializeToDocument(geometryCollection);

        Assert.True(JsonElement.DeepEquals(expectedJson.RootElement, resultJson.RootElement));
    }
}
