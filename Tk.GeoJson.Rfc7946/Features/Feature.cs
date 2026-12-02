using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Features;

/// <summary>
/// A union type representing a Feature identifier. This can be either a string or a double.
/// </summary>
public readonly union FeatureIdentifier(string, double);

/// <summary>
/// A GeoJSON type used to represent spacially bound data.
/// </summary>
/// <typeparam name="TGeometry">The type representing the Geometry property. Can be nullable.</typeparam>
/// <typeparam name="TProperties">The type representing the Properties property. Can be nullable.</typeparam>
public class Feature<TGeometry, TProperties> : GeoJsonObject
    where TGeometry : IGeoJsonGeometry?
{
    public Feature(TGeometry geometry, TProperties properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) 
        : base(bbox)
    {
        if (geometry is not GeometryGeoJsonObject and not IUnion)
        {
            throw new ArgumentException("Geometry should either be a standard GeoJSON geometry type or a union containing geometry types.");
        }

        Id = id;
        Geometry = geometry;
        Properties = properties;
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.Feature;

    /// <summary>
    /// Represents the "id" property in a feature. This will contain a unique identifier for the feature.
    /// </summary>
    /// <remarks>
    /// This field is optional and can be null. If null, this property will be omitted from the JSON output. 
    /// </remarks>
    [JsonPropertyName("id")]
    [JsonPropertyOrder(-1)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FeatureIdentifier? Id { get; }

    /// <summary>
    /// Represents the "geometry" property in a feature. This will contain a <see cref="IGeoJsonGeometry"/> that maps to a supported geometry type listed in the rfc standard.
    /// </summary>
    [JsonPropertyName("geometry")]
    [JsonPropertyOrder(2)]
    public TGeometry Geometry { get; }

    /// <summary>
    /// Represents the "properties" property in a feature. This will contain a user defined type that maps to the properties of the feature. This can be null if the feature has no properties.
    /// </summary>
    [JsonPropertyName("properties")]
    [JsonPropertyOrder(3)]
    public TProperties Properties { get; }
}

/// <inheritdoc/>
/// <typeparam name="TProperties">The type representing "properties".</typeparam>
public class Feature<TProperties> : Feature<GeometryGeoJsonObject?, TProperties>
{
    public Feature(GeometryGeoJsonObject? geometry, TProperties properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }
}

/// <inheritdoc/>
public class Feature : Feature<GeometryGeoJsonObject?, JsonObject?>
{
    public Feature(GeometryGeoJsonObject? geometry, JsonObject? properties, FeatureIdentifier? id = null, BoundingBox? bbox = null) : base(geometry, properties, id, bbox)
    {
    }
}