using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Features;

/// <summary>
/// Reporesents a collection of Feature GeoJSON objects.
/// </summary>
/// <typeparam name="TFeatureGeometry">The type used for each feature Geometry property. Can be nullable.</typeparam>
/// <typeparam name="TFeatureProperties">The type used for each feature Properties property. Can be nullable.</typeparam>
public class FeatureCollection<TFeatureGeometry, TFeatureProperties> : GeoJsonObject
    where TFeatureGeometry : IGeoJsonGeometry?
    where TFeatureProperties : class?
{
    public FeatureCollection(IList<Feature<TFeatureGeometry, TFeatureProperties>> features, BoundingBox? bbox = null) 
        : base(bbox)
    {
        Type featureGeometry = typeof(TFeatureGeometry);
        bool isUnion = featureGeometry.IsAssignableTo(typeof(IUnion));

        if (!featureGeometry.IsAssignableTo(typeof(GeometryGeoJsonObject)) && !isUnion)
        {
            throw new ArgumentException("Geometry should either be a standard GeoJSON geometry type or a union containing geometry types.");
        }

        if (isUnion)
        {
            var typeClassifier = featureGeometry.GetCustomAttribute<JsonUnionAttribute>(false);
            if (typeClassifier == null || typeClassifier.TypeClassifier != typeof(GeometryUnionTypesClassifierFactory))
            {
                throw new ArgumentException($"A geometry union must use the {nameof(GeometryUnionTypesClassifierFactory)} as a json union type classifier.");
            }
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