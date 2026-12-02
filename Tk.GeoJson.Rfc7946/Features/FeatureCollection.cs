using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Features;

/// <summary>
/// Reporesents a collection of spacially bound data.
/// </summary>
/// <typeparam name="TFeature">The type signature for the features.</typeparam>
/// <typeparam name="TFeatureGeometry">The type used for each feature Geometry property. Can be nullable.</typeparam>
/// <typeparam name="TFeatureProperties">The type used for each feature Properties property. Can be nullable.</typeparam>
public class FeatureCollection<TFeature, TFeatureGeometry, TFeatureProperties> : GeoJsonObject
    where TFeatureGeometry : IGeoJsonGeometry?
    where TFeature: Feature<TFeatureGeometry, TFeatureProperties>
{
    public FeatureCollection(IList<TFeature> features, BoundingBox? bbox = null) 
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
    public IList<TFeature> Features { get; }
}

/// <inheritdoc/>
/// <typeparam name="TFeatureGeometry">The type for a feature geometry.</typeparam>
/// <typeparam name="TFeatureProperties">The type representing "properties" for each feature.</typeparam>
public class FeatureCollection<TFeatureGeometry, TFeatureProperties> : FeatureCollection<Feature<TFeatureGeometry, TFeatureProperties>, TFeatureGeometry, TFeatureProperties>
    where TFeatureGeometry : IGeoJsonGeometry?
{
    public FeatureCollection(IList<Feature<TFeatureGeometry, TFeatureProperties>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}
/// <inheritdoc/>
public class FeatureCollection : FeatureCollection<Feature<GeometryGeoJsonObject?, JsonObject?>, GeometryGeoJsonObject?, JsonObject?>
{
    public FeatureCollection(IList<Feature<GeometryGeoJsonObject?, JsonObject?>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}