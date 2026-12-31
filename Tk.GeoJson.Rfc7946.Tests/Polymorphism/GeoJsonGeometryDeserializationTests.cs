using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Polymorphism;

public class GeoJsonGeometryDeserializationTests
{
    [Fact]
    public void Deserialization_WithPointJson_ReturnsGeoJsonPoint()
    {
        string json = """
            {
                "type": "Point",
                "coordinates": [12.2345, 123.312]
            }
            """;

        GeoJsonCoordinates coord = new(12.2345, 123.312);
        GeoJsonGeometryObject expected = new GeoJsonPoint(coord);

        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);
        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithMultiPointJson_ReturnsGeoJsonMultiPoint()
    {
        string json = """
            {
                "type": "MultiPoint",
                "coordinates": [
                    [1, 1],
                    [43, 23],
                    [-12, -94]
                ]
            }
            """;

        GeoJsonCoordinates[] coords =
        [
            new GeoJsonCoordinates(1, 1),
            new GeoJsonCoordinates(43, 23),
            new GeoJsonCoordinates(-12, -94)
        ];

        GeoJsonGeometryObject expected = new GeoJsonMultiPoint(coords);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithLineStringJson_ReturnsGeoJsonLineString()
    {
        string json = """
            {
                "type": "LineString",
                "coordinates": [
                    [1, 1],
                    [2, 1],
                    [3, 1]
                ]
            }
            """;

        LineStringCoordinates coords = new([
            new GeoJsonCoordinates(1, 1),
            new GeoJsonCoordinates(2, 1),
            new GeoJsonCoordinates(3, 1)
        ]);

        GeoJsonGeometryObject expected = new GeoJsonLineString(coords);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithMultiLineStringJson_ReturnsGeoJsonMultiLineString()
    {
        string json = """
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
            """;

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

        GeoJsonGeometryObject expected = new GeoJsonMultiLineString(coords);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithPolygonJson_ReturnsGeoJsonPolygon()
    {
        string json = """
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
            """;

        PolygonCoordinates coords = new([
                new LinearRingCoordinates([
                    new GeoJsonCoordinates(0, 0),
                    new GeoJsonCoordinates(1, 0),
                    new GeoJsonCoordinates(1, 1),
                    new GeoJsonCoordinates(0, 1),
                    new GeoJsonCoordinates(0, 0)
                ])
            ]);

        GeoJsonGeometryObject expected = new GeoJsonPolygon(coords);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithMultiPolygonJson_ReturnsGeoJsonMultiPolygon()
    {
        string json = """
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
            """;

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

        GeoJsonGeometryObject expected = new GeoJsonMultiPolygon(coords);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialization_WithGeometrtyCollectionJson_ReturnsGeoJsonGeometryCollection()
    {
        string json = """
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
            """;

        GeoJsonCoordinates pointCoord = new(12, 23);
        GeoJsonPoint point = new(pointCoord);

        LineStringCoordinates lineStringCoords = new([
            new GeoJsonCoordinates(12, 32),
            new GeoJsonCoordinates(12, 40)
        ]);

        GeoJsonLineString lineString = new(lineStringCoords);
        GeoJsonGeometryObject expected = new GeoJsonGeometryCollection([point, lineString]);
        GeoJsonGeometryObject? result = JsonSerializer.Deserialize<GeoJsonGeometryObject>(json);

        Assert.Equivalent(expected, result);
    }
}
