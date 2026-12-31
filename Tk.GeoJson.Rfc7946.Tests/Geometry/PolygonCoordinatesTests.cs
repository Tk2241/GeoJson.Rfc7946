using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests.Geometry;

public class PolygonCoordinatesTests
{
    public static TheoryData<GeoJsonCoordinates[][], string> PolygonTestData { get; } =
    [
        new(
        [
            [
                new GeoJsonCoordinates(0, 0),
                new GeoJsonCoordinates(1, 0),
                new GeoJsonCoordinates(2, 0),
                new GeoJsonCoordinates(3, 0),
                new GeoJsonCoordinates(4, 0),
                new GeoJsonCoordinates(5, 0),
                new GeoJsonCoordinates(5, 1),
                new GeoJsonCoordinates(4, 2),
                new GeoJsonCoordinates(3, 4),
                new GeoJsonCoordinates(2, 4),
                new GeoJsonCoordinates(1, 4),
                new GeoJsonCoordinates(0, 0)
            ]
        ], "[[[0,0],[1,0],[2,0],[3,0],[4,0],[5,0],[5,1],[4,2],[3,4],[2,4],[1,4],[0,0]]]")
        {
            TestDisplayName = "Valid Polygon with 1 ring"
        },
        new(
        [
            [
                new GeoJsonCoordinates(0, 0),
                new GeoJsonCoordinates(1, 0),
                new GeoJsonCoordinates(2, 0),
                new GeoJsonCoordinates(3, 0),
                new GeoJsonCoordinates(4, 0),
                new GeoJsonCoordinates(5, 0),
                new GeoJsonCoordinates(5, 1),
                new GeoJsonCoordinates(4, 2),
                new GeoJsonCoordinates(3, 4),
                new GeoJsonCoordinates(2, 4),
                new GeoJsonCoordinates(1, 4),
                new GeoJsonCoordinates(0, 0)
            ],
            [
                new GeoJsonCoordinates(1, 1),
                new GeoJsonCoordinates(1, 2),
                new GeoJsonCoordinates(2, 2),
                new GeoJsonCoordinates(2, 1),
                new GeoJsonCoordinates(1, 1)
            ]
        ], "[[[0,0],[1,0],[2,0],[3,0],[4,0],[5,0],[5,1],[4,2],[3,4],[2,4],[1,4],[0,0]],[[1,1],[1,2],[2,2],[2,1],[1,1]]]")
        {
            TestDisplayName = "Valid Polygon with 2 rings"
        }
    ];

    [Theory]
    [MemberData(nameof(PolygonTestData))]
    public void Serialization_WithValidPolygon_ReturnsPolygonJsonArray(GeoJsonCoordinates[][] polygonCoords, string expected)
    {
        PolygonCoordinates polygon = ConstructPolygonCoordinates(polygonCoords);  
        string result = JsonSerializer.Serialize(polygon);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(PolygonTestData))]
    public void Deserialization_WithValidPolygon_ReturnsPolygonCoordinates(GeoJsonCoordinates[][] polygonCoords, string json)
    {
        PolygonCoordinates expected = ConstructPolygonCoordinates(polygonCoords);
        PolygonCoordinates? result = JsonSerializer.Deserialize<PolygonCoordinates>(json);

        Assert.Equal<LinearRingCoordinates>(expected, result);
    }

    private static PolygonCoordinates ConstructPolygonCoordinates(GeoJsonCoordinates[][] polygonCoords)
    {
        List<LinearRingCoordinates> polygonList = [];
        foreach (GeoJsonCoordinates[] linearRingCoords in polygonCoords)
        {
            polygonList.Add(new LinearRingCoordinates(linearRingCoords));
        }

        return new PolygonCoordinates(polygonList);
    }
}
