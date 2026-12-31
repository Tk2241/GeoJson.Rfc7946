using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Geometry;

public class PolygonCoordinatesTests
{
    public static TheoryData<GeoJsonCoordinate[][], string> PolygonTestData { get; } =
    [
        new(
        [
            [
                new GeoJsonCoordinate(0, 0),
                new GeoJsonCoordinate(1, 0),
                new GeoJsonCoordinate(2, 0),
                new GeoJsonCoordinate(3, 0),
                new GeoJsonCoordinate(4, 0),
                new GeoJsonCoordinate(5, 0),
                new GeoJsonCoordinate(5, 1),
                new GeoJsonCoordinate(4, 2),
                new GeoJsonCoordinate(3, 4),
                new GeoJsonCoordinate(2, 4),
                new GeoJsonCoordinate(1, 4),
                new GeoJsonCoordinate(0, 0)
            ]
        ], "[[[0,0],[1,0],[2,0],[3,0],[4,0],[5,0],[5,1],[4,2],[3,4],[2,4],[1,4],[0,0]]]")
        {
            TestDisplayName = "Valid Polygon with 1 ring"
        },
        new(
        [
            [
                new GeoJsonCoordinate(0, 0),
                new GeoJsonCoordinate(1, 0),
                new GeoJsonCoordinate(2, 0),
                new GeoJsonCoordinate(3, 0),
                new GeoJsonCoordinate(4, 0),
                new GeoJsonCoordinate(5, 0),
                new GeoJsonCoordinate(5, 1),
                new GeoJsonCoordinate(4, 2),
                new GeoJsonCoordinate(3, 4),
                new GeoJsonCoordinate(2, 4),
                new GeoJsonCoordinate(1, 4),
                new GeoJsonCoordinate(0, 0)
            ],
            [
                new GeoJsonCoordinate(1, 1),
                new GeoJsonCoordinate(1, 2),
                new GeoJsonCoordinate(2, 2),
                new GeoJsonCoordinate(2, 1),
                new GeoJsonCoordinate(1, 1)
            ]
        ], "[[[0,0],[1,0],[2,0],[3,0],[4,0],[5,0],[5,1],[4,2],[3,4],[2,4],[1,4],[0,0]],[[1,1],[1,2],[2,2],[2,1],[1,1]]]")
        {
            TestDisplayName = "Valid Polygon with 2 rings"
        }
    ];

    [Theory]
    [MemberData(nameof(PolygonTestData))]
    public void Serialization_WithValidPolygon_ReturnsPolygonJsonArray(GeoJsonCoordinate[][] polygonCoords, string expected)
    {
        PolygonCoordinates polygon = ConstructPolygonCoordinates(polygonCoords);  
        string result = JsonSerializer.Serialize(polygon);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(PolygonTestData))]
    public void Deserialization_WithValidPolygon_ReturnsPolygonCoordinates(GeoJsonCoordinate[][] polygonCoords, string json)
    {
        PolygonCoordinates expected = ConstructPolygonCoordinates(polygonCoords);
        PolygonCoordinates? result = JsonSerializer.Deserialize<PolygonCoordinates>(json);

        Assert.Equal<LinearRingCoordinates>(expected, result);
    }

    private static PolygonCoordinates ConstructPolygonCoordinates(GeoJsonCoordinate[][] polygonCoords)
    {
        List<LinearRingCoordinates> polygonList = [];
        foreach (GeoJsonCoordinate[] linearRingCoords in polygonCoords)
        {
            polygonList.Add(new LinearRingCoordinates(linearRingCoords));
        }

        return new PolygonCoordinates(polygonList);
    }
}
