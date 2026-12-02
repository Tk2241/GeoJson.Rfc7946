using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Features;

/// <summary>
/// Reporesents a collection of spacially bound data.
/// </summary>
/// <typeparam name="TFeatureGeometry">The type used for each feature Geometry property. Can be nullable.</typeparam>
/// <typeparam name="TFeatureProperties">The type used for each feature Properties property. Can be nullable.</typeparam>
public class FeatureCollection<TFeatureGeometry, TFeatureProperties> : GeoJsonObject
    where TFeatureGeometry : IGeoJsonGeometry?
{
    public FeatureCollection(IList<Feature<TFeatureGeometry, TFeatureProperties>> features, BoundingBox? bbox = null) 
        : base(bbox)
    {
        Type featureGeometry = typeof(TFeatureGeometry);

        if (!featureGeometry.IsAssignableTo(typeof(GeometryGeoJsonObject)) && !featureGeometry.IsAssignableTo(typeof(IUnion)))
        {
            throw new ArgumentException("Geometry should either be a standard GeoJSON geometry type or a union containing geometry types.");
        }

        Features = features;
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.FeatureCollection;

    /// <summary>
    /// Represents the "features" property in a feature collection. This will contain a list of <see cref="Feature{TGeometry, TFeatureProperties}"/> objects.
    /// </summary>
    [JsonPropertyName("features")]
    [JsonPropertyOrder(2)]
    public IList<Feature<TFeatureGeometry, TFeatureProperties>> Features { get; }
}

/// <inheritdoc/>
/// <typeparam name="TFeatureProperties">The type representing "properties" for each feature.</typeparam>
public class FeatureCollection<TFeatureProperties> : FeatureCollection<GeometryGeoJsonObject?, TFeatureProperties>
{
    public FeatureCollection(IList<Feature<GeometryGeoJsonObject?, TFeatureProperties>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}

/// <inheritdoc/>
public class FeatureCollection : FeatureCollection<GeometryGeoJsonObject?, JsonObject>
{
    public FeatureCollection(IList<Feature<GeometryGeoJsonObject?, JsonObject>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}