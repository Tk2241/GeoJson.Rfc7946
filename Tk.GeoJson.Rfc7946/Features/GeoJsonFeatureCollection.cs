using System.Collections.ObjectModel;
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
public class GeoJsonFeatureCollection<TFeature, TFeatureGeometry, TFeatureProperties> : GeoJsonObject
    where TFeatureGeometry : IGeoJsonGeometry?
    where TFeature: GeoJsonFeature<TFeatureGeometry, TFeatureProperties>
{
    public GeoJsonFeatureCollection(IList<TFeature> features, BoundingBox? bbox = null) 
        : base(bbox)
    {
        Type featureGeometry = Nullable.GetUnderlyingType(typeof(TFeatureGeometry)) ?? typeof(TFeatureGeometry);
        if (!featureGeometry.IsAssignableTo(typeof(GeoJsonGeometryObject)) && !featureGeometry.IsDefined(typeof(UnionAttribute), false))
        {
            throw new ArgumentException($"Geometry should either be a standard GeoJSON geometry type or a union containing geometry types. Provided type: {featureGeometry.Name}");
        }

        if (features is ReadOnlyCollection<TFeature> readOnlyFeatures)
        {
            Features = readOnlyFeatures;
        }
        else
        {
            Features = new ReadOnlyCollection<TFeature>(features);
        }
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.FeatureCollection;

    /// <summary>
    /// Represents the "features" property in a feature collection. This will contain a list of <see cref="GeoJsonFeature{TGeometry, TFeatureProperties}"/> objects.
    /// </summary>
    [JsonPropertyName("features")]
    [JsonPropertyOrder(2)]
    public IList<TFeature> Features { get; }
}

/// <inheritdoc/>
/// <typeparam name="TFeatureGeometry">The type for a feature geometry.</typeparam>
/// <typeparam name="TFeatureProperties">The type representing "properties" for each feature.</typeparam>
public class GeoJsonFeatureCollection<TFeatureGeometry, TFeatureProperties> : GeoJsonFeatureCollection<GeoJsonFeature<TFeatureGeometry, TFeatureProperties>, TFeatureGeometry, TFeatureProperties>
    where TFeatureGeometry : IGeoJsonGeometry?
{
    public GeoJsonFeatureCollection(IList<GeoJsonFeature<TFeatureGeometry, TFeatureProperties>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}
/// <inheritdoc/>
public class GeoJsonFeatureCollection : GeoJsonFeatureCollection<GeoJsonFeature<GeoJsonGeometryObject?, JsonObject?>, GeoJsonGeometryObject?, JsonObject?>
{
    public GeoJsonFeatureCollection(IList<GeoJsonFeature<GeoJsonGeometryObject?, JsonObject?>> features, BoundingBox? bbox = null) : base(features, bbox)
    {
    }
}