using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946;

/// <summary>
/// A <see cref="JsonTypeClassifierFactory"/> that adds support for using union types as <see cref="IGeoJsonGeometry"/>.
/// You can use this to control what geometries are allowed when serializing or deserializing.
/// </summary>
public sealed class GeometryUnionTypeClassifierFactory : JsonTypeClassifierFactory
{
    private static readonly Dictionary<GeoJsonObjectTypes, Type> _supportedGeometryTypes = new()
    {
        [GeoJsonObjectTypes.Point] = typeof(GeoJsonPoint),
        [GeoJsonObjectTypes.MultiPoint] = typeof(GeoJsonMultiPoint),
        [GeoJsonObjectTypes.LineString] = typeof(GeoJsonLineString),
        [GeoJsonObjectTypes.MultiLineString] = typeof(GeoJsonMultiLineString),
        [GeoJsonObjectTypes.Polygon] = typeof(GeoJsonPolygon),
        [GeoJsonObjectTypes.MultiPolygon] = typeof(GeoJsonMultiPolygon),
        [GeoJsonObjectTypes.GeometryCollection] = typeof(GeoJsonGeometryCollection)
    };

    /// <summary>
    /// Tests if a type is a union and is <see cref="IGeoJsonGeometry"/>.
    /// </summary>
    /// <param name="context">The context containing the type being evaluated.</param>
    /// <returns>A <see langword="bool"/> indicating whether a type can be classified by this factory.</returns>
    public override bool CanClassify(JsonTypeClassifierContext context)
    {
        return context.Kind == JsonTypeClassifierKind.Union
            && context.DeclaringType.IsAssignableTo(typeof(IGeoJsonGeometry));
    }

    /// <summary>
    /// Creates a <see cref="JsonTypeClassifier"/> that maps json to union type cases based on the "type" property value.
    /// </summary>
    /// <param name="context">The classifier context used for creating the delegate.</param>
    /// <param name="options"></param>
    /// <returns>A delegate that maps type property to a union case.</returns>
    /// <exception cref="NotSupportedException">Thrown when a case type is not derived from <see cref="GeoJsonGeometryObject"/>.</exception>
    /// <exception cref="JsonException">Thrown by delegate when the json being read is invalid for this context.</exception>
    public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
    {
        if (context.UnionCases.Any(type => !type.CaseType.IsSubclassOf(typeof(GeoJsonGeometryObject))))
        {
            throw new NotSupportedException($"All union cases in a geometry union must be a type that derives from {nameof(GeoJsonGeometryObject)}.");
        }

        IReadOnlyDictionary<GeoJsonObjectTypes, Type> allowedGeometryTypes = _supportedGeometryTypes
            .Where(kvp => context.UnionCases.Any(unionCase => unionCase.CaseType == kvp.Value))
            .ToDictionary();

        return (ref reader) =>
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Geometry must be an object.");
            }

            using JsonDocument document = JsonDocument.ParseValue(ref reader);

            if (!document.RootElement.TryGetProperty("type", out JsonElement typeProperty))
            {
                throw new JsonException(@"""type"" property is missing.");
            }

            string? typeValue = typeProperty.GetString();
            if (!Enum.TryParse(typeValue, out GeoJsonObjectTypes type))
            {
                throw new NotSupportedException(@$"""{typeValue}"" is not a supported value for ""type""");
            }

            return allowedGeometryTypes.GetValueOrDefault(type);
        };
    }
}
