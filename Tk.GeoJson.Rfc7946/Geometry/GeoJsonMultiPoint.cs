using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of positions.
/// </summary>
public class GeoJsonMultiPoint : GeometryGeoJsonObject
{
    public GeoJsonMultiPoint(IList<GeoJsonCoordinate> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        if (coordinates is ReadOnlyCollection<GeoJsonCoordinate> points)
        {
            Coordinates = points;
        }
        else
        {
            Coordinates = new ReadOnlyCollection<GeoJsonCoordinate>(coordinates);
        }
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.MultiPoint;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "MultiPoint" type, it will contain an array of arbitrary position arrays.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public IReadOnlyList<GeoJsonCoordinate> Coordinates { get; }
}
