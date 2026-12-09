using System.Text.Json;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Tests;

public class GeometryUnionTypesTests
{
    private readonly JsonSerializerOptions _options;

    public GeometryUnionTypesTests()
    {
        _options = new JsonSerializerOptions();
        _options.TypeClassifiers.Add(new GeometryUnionTypesClassifierFactory());
    }

    [Fact]
    public void Unions_WithValidUnion_SuccessfullySerializes()
    {
        Exception? ex = Record.Exception(() =>
        {
            ValidUnion value = new GeoJsonPoint(new GeoJsonCoordinate(0, 0));
            JsonSerializer.Serialize(value, _options);
        });

        Assert.Null(ex);
    }

    [Fact]
    public void Unions_WithInvalidCase_ThrowsException()
    {
        string expectedMessage = $"All union cases in a geometry union must be a type that derives from {nameof(GeoJsonGeometryObject)}.";
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
        {
            InvalidUnionCase value = new GeoJsonPoint(new GeoJsonCoordinate(1, 1));
            JsonSerializer.Serialize(value, _options);
        });

        Assert.Equal(expectedMessage, ex.Message);
    }
}

public readonly union InvalidUnionCase(GeoJsonPoint, string) : IGeoJsonGeometry
{
    public GeoJsonObjectTypes Type => ((GeoJsonGeometryObject)Value).Type;
}

public readonly union ValidUnion(GeoJsonPoint, GeoJsonMultiPoint) : IGeoJsonGeometry
{
    public GeoJsonObjectTypes Type => ((GeoJsonGeometryObject)Value).Type;
}