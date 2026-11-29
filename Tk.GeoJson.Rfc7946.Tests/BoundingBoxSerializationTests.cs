using System.Text.Json;

namespace Tk.GeoJson.Rfc7946.Tests;

public class BoundingBoxSerializationTests
{
    public static IEnumerable<TheoryDataRow<BoundingBox, string>> SerializationTestData => [
            new(new BoundingBox(1,1, 2, 2), "[1,1,2,2]"),
            new(new BoundingBox(1, 1, 2, 2, 0, 30), "[1,1,0,2,2,30]")
        ];

    public static IEnumerable<TheoryDataRow<string, BoundingBox>> DeserializationTestData => [
            new("[1,1,2,2]", new BoundingBox(1,1, 2, 2)),
            new("[1,1,0,2,2,30]", new BoundingBox(1, 1, 2, 2, 0, 30))
        ];

    [Theory]
    [MemberData(nameof(SerializationTestData))]
    public void Serialize_WithBoundingBox_ReturnsBBoxArray(BoundingBox bbox, string expected)
    {
        string result = JsonSerializer.Serialize(bbox);
        Assert.Equal(expected, result);
    }

    [Theory] 
    [MemberData(nameof(DeserializationTestData))]
    public void Deserialize_WithBBoxString_ReturnsBoundingBox(string bbox, BoundingBox expected)
    {
        BoundingBox? result = JsonSerializer.Deserialize<BoundingBox>(bbox);
        Assert.Equivalent(expected, result);
    }

    [Fact]
    public void Deserialize_WithInvalidSizedBBox_ThrowsJsonException()
    {
        string json = "[1, 2]";
        JsonException ex = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BoundingBox>(json));
        Assert.Equal("A bbox array must contain at least 4 elements.", ex.Message);
    }

    [Fact]
    public void Deserialize_WithOddSizedBBox_ThrowsJsonException()
    {
        string json = "[1, 2, 3, 4, 5]";
        JsonException ex = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<BoundingBox>(json));
        Assert.Equal("A bbox array must have an even number of elements.", ex.Message);
    }
}
