using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a Polygon.
/// </summary>
/// <remarks>
/// A valid Polygon must follow these rules:
/// <list type="bullet">
/// <item>The first element in the array will represent the exterior ring, and subsequent elements will represent interior holes.</item>
/// <item>A linear ring's first and last positions must be identical, and have at least four positions.</item>
/// <item>A Polygon should follow the right-hand rule. The exterior ring should be oriented counterclockwise, and the interior rings should be oriented clockwise.</item>
/// </list>
/// </remarks>
/// 
public class GeoJsonPolygon : GeometryGeoJsonObject
{
    public GeoJsonPolygon(PolygonCoordinates coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        Coordinates = coordinates;
    }

    [JsonConstructor]
    public GeoJsonPolygon(IList<IList<GeoJsonCoordinate>> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        List<LinearRingCoordinates> polygon = [];
        foreach (IList<GeoJsonCoordinate> linearRing in coordinates)
        {
            polygon.Add(new LinearRingCoordinates(linearRing));
        }

        Coordinates = new PolygonCoordinates(polygon);
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.Polygon;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "Polygon" type, it will contain an array of linear rings.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public PolygonCoordinates Coordinates { get; }
}
