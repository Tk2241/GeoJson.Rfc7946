using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Converters;
using Tk.GeoJson.Rfc7946.Features;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946;

/// <summary>
/// Top level class representing all GeoJSON types.
/// </summary>
/// <remarks>
/// You should not directly inherit this class. Inheriting this class directly implies extending the type property which is not supported in rfc 7946.
/// Attempting to serialize or deserialize a a custom <see cref="GeoJsonObject"/> type will result in <see cref="NotSupportedException"/> being thrown.
/// <para> 
/// Deserializing a Feature will create a <see cref="GeoJsonFeature{TGeometry, TProperties}"/>, where TGeometry is <see cref="IGeoJsonGeometry"/>? and TProperties is <see cref="System.Text.Json.Nodes.JsonObject"/>?. 
/// Deserializing a FeatureCollection will create a <see cref="GeoJsonFeatureCollection{TGeometry, TFeatureProperties}"/>, where TGeometry is <see cref="IGeoJsonGeometry"/>? and TFeatureProperties is <see cref="System.Text.Json.Nodes.JsonObject"/>?.
/// </para>
/// </remarks>
[JsonConverter(typeof(GeoJsonConverter))]
public abstract class GeoJsonObject
{
    protected GeoJsonObject(BoundingBox? bbox)
    {
        BBox = bbox;
    }

    /// <summary>
    /// Represents the "type" property in a GeoJSON object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("type")]
    [JsonPropertyOrder(0)]
    public abstract GeoJsonObjectTypes Type { get; }

    /// <summary>
    /// Represents the "bbox" property in a GeoJSON object. 
    /// <see cref="BoundingBox"/> instances map to a json array in the order of [west, south, east, north] for 2D bounding boxes and [west, south, minAlt, east, north, maxAlt] for 3D bounding boxes.
    /// </summary>
    /// <remarks>Optional. When null, the property is omitted from JSON.</remarks>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bbox")]
    [JsonPropertyOrder(1)]
    public BoundingBox? BBox { get; }
}
