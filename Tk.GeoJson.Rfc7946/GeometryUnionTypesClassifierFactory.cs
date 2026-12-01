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
        [GeoJsonObjectTypes.Point] = typeof(Point),
        [GeoJsonObjectTypes.MultiPoint] = typeof(MultiPoint),
        [GeoJsonObjectTypes.LineString] = typeof(LineString),
        [GeoJsonObjectTypes.MultiLineString] = typeof(MultiLineString),
        [GeoJsonObjectTypes.Polygon] = typeof(Polygon),
        [GeoJsonObjectTypes.MultiPolygon] = typeof(MultiPolygon),
        [GeoJsonObjectTypes.GeometryCollection] = typeof(GeometryCollection)
    };

    public override bool CanClassify(JsonTypeClassifierContext context)
    {
        return context.Kind == JsonTypeClassifierKind.Union 
            && context.DeclaringType.IsAssignableTo(typeof(IGeoJsonGeometry))
            && context.UnionCases.All(unionCase => unionCase.CaseType.IsSubclassOf(typeof(GeometryGeoJsonObject)));
    }

    public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
    {
        HashSet<Type> unionCaseTypes = context.UnionCases
            .Select(uc => uc.CaseType)
            .ToHashSet();
        
        IReadOnlyDictionary<GeoJsonObjectTypes, Type> allowedGeometryTypes = _supportedGeometryTypes
            .Where(kvp => unionCaseTypes.Contains(kvp.Value))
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
