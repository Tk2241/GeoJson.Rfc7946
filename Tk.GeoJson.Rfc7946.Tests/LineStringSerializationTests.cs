using System.Text.Json;

namespace Tk.GeoJson.Rfc7946.Tests;

public class LineStringSerializationTests
{
    public static IEnumerable<TheoryDataRow<Position[], string>> SerializeTestData => [
        new TheoryDataRow<Position[], string>([
            new Position(0, 0),
            new Position(1, 0),
        ], "[[0,0],[1,0]]")
        {
            TestDisplayName = "Valid 2D line string."
        },
        new TheoryDataRow<Position[], string>([
            new Position(0, 0, 0),
            new Position(1, 0, 0),
            ], "[[0,0,0],[1,0,0]]")
        {
            TestDisplayName = "Valid 3D line string."
        }];

    public static IEnumerable<TheoryDataRow<string, Position[]>> DeserializeTestData => [
        new TheoryDataRow<string, Position[]>("[[0,0],[1,0]]", [new Position(0, 0), new Position(1, 0)])
        {
            TestDisplayName = "Valid 2D line string."
        },
        new TheoryDataRow<string, Position[]>("[[0,0,0],[1,0,0]]", [
            new Position(0, 0, 0),
            new Position(1, 0, 0)
            ])
        {
            TestDisplayName = "Valid 3D line string."
        }
        ];

    [Theory]
    [MemberData(nameof(SerializeTestData))]
    public void Serialize_WithValidLineString_ReturnsJsonArrayString(Position[] positions, string expected)
    {
        LineStringCoordinates lineString = new(positions);
        string result = JsonSerializer.Serialize(lineString);
        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(DeserializeTestData))]
    public void Deserialize_WithValidJsonArrayString_ReturnsLineStringCoordinates(string lineString, Position[] expectedPositions)
    {
        LineStringCoordinates expected = new(expectedPositions);
        LineStringCoordinates? result = JsonSerializer.Deserialize<LineStringCoordinates>(lineString);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Deserialize_WithInvalidLineStringLength_ThrowsJsonException()
    {
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            string json = "[[1,0]]";
            JsonSerializer.Deserialize<LineStringCoordinates>(json);
        });

        Assert.Equal("A valid LineString must contain at least 2 positions.", ex.Message);
    }
}
