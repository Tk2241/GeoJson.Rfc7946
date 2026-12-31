using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests;

public class PositionSerializationTests
{
    public static TheoryData<GeoJsonCoordinates, string> SerializeTestData => [
            new(new GeoJsonCoordinates(86.925278, 27.988056), "[86.925278,27.988056]")
            {
                TestDisplayName = "Valid 2D position."
            },
            new(new GeoJsonCoordinates(86.925278, 27.988056, 8848.86), "[86.925278,27.988056,8848.86]")
            {
                TestDisplayName = "Valide 3D position."
            }
        ];

    public static TheoryData<string, GeoJsonCoordinates> DeserializeTestData => [
            new("[86.925278, 27.988056]", new GeoJsonCoordinates(86.925278, 27.988056)) 
            {
                TestDisplayName = "Valid 2D position."
            },
            new("[86.925278, 27.988056, 8848.86]", new GeoJsonCoordinates(86.925278, 27.988056, 8848.86))
            {
                TestDisplayName = "Valid 3D position."
            }
        ];

    [Theory]
    [MemberData(nameof(SerializeTestData))]
    public void Serialize_WithPosition_ReturnsJsonArrayString(GeoJsonCoordinates pos, string expectedJson)
    {
        string resultJson = JsonSerializer.Serialize(pos);
        Assert.Equal(expectedJson, resultJson);
    }

    [Theory]
    [MemberData(nameof(DeserializeTestData))]
    public void Deserialize_WithPositionString_ReturnsPosition(string inputJson, GeoJsonCoordinates expectedPos)
    {
        var result = JsonSerializer.Deserialize<GeoJsonCoordinates>(inputJson);
        Assert.Equivalent(expectedPos, result);
    }

    [Fact]
    public void Deserialize_WithInvalidJsonType_ThrowsJsonException()
    {
        string json = """
            {
                "testProp": 1,
                "testProp2": "string"
            }
            """;

        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            JsonSerializer.Deserialize<GeoJsonCoordinates>(json);
        });

        Assert.Equal("Expected array for Position.", ex.Message);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[1.1]")]
    public void Deserialize_WithInvalidLength_ThrowsJsonException(string json)
    {
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            JsonSerializer.Deserialize<GeoJsonCoordinates>(json);
        });

        Assert.Equal("Expected at least two elements in Position array.", ex.Message);
    }

    [Fact]
    public void Deserialize_WithInvalidElementType_ThrowsJsonException()
    {
        string json = @"[1, ""test string""]";
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            JsonSerializer.Deserialize<GeoJsonCoordinates>(json);
        });

        Assert.Equal("A value in position array is not a number.", ex.Message);
    }

    [Fact]
    public void Deserialize_WithInvalidJsonToken_ThrowsJsonException()
    {
        string json = @"{""test"": 2}";
        JsonException ex = Assert.Throws<JsonException>(() =>
        {
            JsonSerializer.Deserialize<GeoJsonCoordinates>(json);
        });

        Assert.Equal("Expected array for Position.", ex.Message);
    }
}
