using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946;

/// <summary>
/// A <see cref="JsonTypeClassifierFactory"/> that adds support for using union types as <see cref="IGeoJsonGeometry"/>.
/// You can use this to control what geometries are allowed when serializing or deserializing.
/// </summary>
public sealed class GeometryUnionTypesClassifierFactory : JsonTypeClassifierFactory
{
    private static readonly IReadOnlyDictionary<GeoJsonObjectTypes, Type> _supportedGeometryTypes = new Dictionary<GeoJsonObjectTypes, Type>()
    {
        [GeoJsonObjectTypes.Point] = typeof(GeoJsonPoint),
        [GeoJsonObjectTypes.MultiPoint] = typeof(GeoJsonMultiPoint),
        [GeoJsonObjectTypes.LineString] = typeof(GeoJsonLineString),
        [GeoJsonObjectTypes.MultiLineString] = typeof(GeoJsonMultiLineString),
        [GeoJsonObjectTypes.Polygon] = typeof(GeoJsonPolygon),
        [GeoJsonObjectTypes.MultiPolygon] = typeof(GeoJsonMultiPolygon),
        [GeoJsonObjectTypes.GeometryCollection] = typeof(GeoJsonGeometryCollection)
    };

    public override bool CanClassify(JsonTypeClassifierContext context)
    {
        return context.Kind == JsonTypeClassifierKind.Union
            && context.DeclaringType.IsAssignableTo(typeof(IGeoJsonGeometry));
    }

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
