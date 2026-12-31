using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a single position.
/// </summary>
public class GeoJsonPoint : GeoJsonGeometryObject
{
    public GeoJsonPoint(GeoJsonCoordinates coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        Coordinates = coordinates;
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.Point;

    /// <summary>
    /// The object's coordinates as a Position.
    /// </summary>
    /// <remarks>Required; must be provided during object initialization.</remarks>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public GeoJsonCoordinates Coordinates { get; }
}
