using System.Text.Json;

namespace Tk.GeoJson.Rfc7946.Tests;

public class LinearRingSerializationTests
{
    public static IEnumerable<TheoryDataRow<Position[], string>> SerializeTestData => [
        new TheoryDataRow<Position[], string>([
                new Position(0, 0),
                new Position(1, 0),
                new Position(2, 0),
                new Position(0, 0)
            ], "[[0,0],[1,0],[2,0],[0,0]]")
        {
            TestDisplayName = "Valid 2D linear ring."
        },
        new TheoryDataRow<Position[], string>([
                new Position(0, 0, 0),
                new Position(1, 0, 0),
                new Position(2, 0, 0),
                new Position(0, 0, 0),
            ],"[[0,0,0],[1,0,0],[2,0,0],[0,0,0]]") 
        { 
            TestDisplayName = "Valid 3D linear ring." 
        }
        ];

    public static IEnumerable<TheoryDataRow<string, Position[]>> DeserializeTestData => [
            new TheoryDataRow<string, Position[]>("[[0,0],[1,0],[2,0],[0,0]]", [
                    new Position(0, 0),
                    new Position(1, 0),
                    new Position(2, 0),
                    new Position(0, 0)
                ])
            {
                TestDisplayName = "Valid 2D linear ring."
            },
            new TheoryDataRow<string, Position[]>("[[0,0,0],[1,0,0],[2,0,0],[0,0,0]]",[
                    new Position(0, 0, 0),
                    new Position(1, 0, 0),
                    new Position(2, 0, 0),
                    new Position(0, 0, 0),
                ])
            {
                TestDisplayName = "Valid 3D linear ring."
            }
        ];

    [Theory]
    [MemberData(nameof(SerializeTestData))]
    public void Serialize_WithValidLinearRing_ReturnsJsonArray(Position[] linearRingCoordinates, string expected)
    {
        LinearRingCoordinates positions = new(linearRingCoordinates);
        string result = JsonSerializer.Serialize(positions);
        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(DeserializeTestData))]
    public void Deserialize_WithValidLinearRingJson_ReturnsLinearRingCoordinates(string json, Position[] linearRing)
    {
        LinearRingCoordinates expected = new(linearRing);
        LinearRingCoordinates? result = JsonSerializer.Deserialize<LinearRingCoordinates>(json);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("[[0,0],[1,0],[0,0]]", "A valid LinearRing must contain at least 4 positions", TestDisplayName = "Invalid linear ring length.")]
    [InlineData("[[0,0],[1,0],[2,0],[3,0]]", "A valid LinearRing's first and last position must be equal.", TestDisplayName = "Unclosed linear ring.")]
    public void Deserialize_WithInvalidRing_ThrowsJsonException(string json, string expected)
    {
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            JsonSerializer.Deserialize<LinearRingCoordinates>(json);
        });

        Assert.Equal(expected, ex.Message);
    }
}
