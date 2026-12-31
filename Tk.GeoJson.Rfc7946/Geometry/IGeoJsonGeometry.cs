using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Converters;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// Represents a geometry type.
/// </summary>
/// <remarks>
/// You should only implement this interface if you are defining a geometry union type. Implementing this interface to add custom GeoJSON geometry types is not supported.
/// </remarks>
public interface IGeoJsonGeometry;

/// <summary>
/// A GeoJSON object representing points, curves, and surfaces in a coordinate space.
/// </summary>
[JsonConverter(typeof(GeometryGeoJsonConverter))]
public closed class GeoJsonGeometryObject : GeoJsonObject, IGeoJsonGeometry
{
    protected GeoJsonGeometryObject(BoundingBox? bbox) : base(bbox)
    {
        
    }
}