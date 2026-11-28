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
    private readonly IReadOnlyDictionary<GeoJsonObjectTypes, Type> _geometryTypesLookup;

    public GeometryUnionTypesClassifierFactory()
    {
        _geometryTypesLookup = new Dictionary<GeoJsonObjectTypes, Type>()
        {
            [GeoJsonObjectTypes.Point] = typeof(Point),
            [GeoJsonObjectTypes.MultiPoint] = typeof(MultiPoint),
            [GeoJsonObjectTypes.LineString] = typeof(LineString),
            [GeoJsonObjectTypes.MultiLineString] = typeof(MultiLineString),
            [GeoJsonObjectTypes.Polygon] = typeof(Polygon),
            [GeoJsonObjectTypes.MultiPolygon] = typeof(MultiPolygon),
            [GeoJsonObjectTypes.GeometryCollection] = typeof(GeometryCollection)
        };
    }

    public override bool CanClassify(JsonTypeClassifierContext context)
    {
        HashSet<Type> geometryTypes = [.. _geometryTypesLookup.Values];

        return context.Kind == JsonTypeClassifierKind.Union 
            && typeof(IGeoJsonGeometry).IsAssignableFrom(context.DeclaringType)
            && context.UnionCases.All(unionCase => geometryTypes.Contains(unionCase.CaseType));
    }

    public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
    {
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

            return _geometryTypesLookup.GetValueOrDefault(type);
        };
    }
}
