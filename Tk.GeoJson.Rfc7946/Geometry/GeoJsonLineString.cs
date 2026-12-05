using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a sequence of positions.
/// </summary>
public class GeoJsonLineString : GeoJsonGeometryObject
{
    public GeoJsonLineString(LineStringCoordinates coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        Coordinates = coordinates;
    }

    [JsonConstructor]
    public GeoJsonLineString(IList<GeoJsonCoordinate> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        Coordinates = new LineStringCoordinates(coordinates);
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.LineString;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "LineString" type, it will contain an array of sequential position arrays.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public LineStringCoordinates Coordinates { get; }
}
