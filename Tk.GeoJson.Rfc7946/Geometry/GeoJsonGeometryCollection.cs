using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of geometries.
/// </summary>
public class GeoJsonGeometryCollection : GeoJsonGeometryObject
{
    public GeoJsonGeometryCollection(IList<GeoJsonGeometryObject> geometries, BoundingBox? bbox = null) : base(bbox)
    {
        if (geometries is ReadOnlyCollection<GeoJsonGeometryObject> readonlyGeometries)
        {
            Geometries = readonlyGeometries;
        }
        else
        {
            Geometries = new ReadOnlyCollection<GeoJsonGeometryObject>(geometries);
        }
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.GeometryCollection;

    /// <summary>
    /// Represents the "geometries" property in a GeometryCollection GeoJSON object. This will contain a list of other geometry GeoJSON types.
    /// </summary>
    [JsonPropertyName("geometries")]
    [JsonPropertyOrder(2)]
    public IReadOnlyList<GeoJsonGeometryObject> Geometries { get; }
}