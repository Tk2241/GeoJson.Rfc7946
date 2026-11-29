using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Converters;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// An interface representing a geometry GeoJSON type.
/// </summary>
/// <remarks>
/// You should only implement this interface if you are defining a geometry union type. Implementing this interface to add custom GeoJSON geometry types is not supported in Rfc 7946
/// and doing this will result in <see cref="GeometryGeoJsonConverter{TGeometry}"/> throwing <see cref="NotSupportedException"/>.
/// </remarks>
[JsonConverter(typeof(GeometryInterfaceJsonConverter))]
public interface IGeoJsonGeometry
{
    /// <summary>
    /// Represents the "type" property in a geometry GeoJSON object.
    /// </summary>
    [JsonPropertyName("type")]
    public GeoJsonObjectTypes Type { get; }
}


/// <summary>
/// An abstract class representing the standard geometry GeoJSON types.
/// </summary>
[JsonConverter(typeof(GeometryGeoJsonObjectConverter))]
public closed class GeometryGeoJsonObject : GeoJsonObject, IGeoJsonGeometry
{
    protected GeometryGeoJsonObject(BoundingBox? bbox) : base(bbox)
    {
        
    }
}