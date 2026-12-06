using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of polygons.
/// </summary>
public class GeoJsonMultiPolygon : GeoJsonGeometryObject
{
    public GeoJsonMultiPolygon(IList<PolygonCoordinates> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        if (coordinates is ReadOnlyCollection<PolygonCoordinates> polygons)
        {
            Coordinates = polygons;
        }
        else
        {
            Coordinates = new ReadOnlyCollection<PolygonCoordinates>(coordinates);
        }
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.MultiPolygon;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "MultiPolygon" type, it will contain an array of polygons.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public IList<PolygonCoordinates> Coordinates { get; }
}
