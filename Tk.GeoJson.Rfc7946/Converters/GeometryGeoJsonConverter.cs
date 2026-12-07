using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that is responsible for converting an <see cref="GeoJsonGeometryObject"/> to and from a JSON object that is representing a geometry GeoJSON type.
/// </summary>
public sealed class GeometryGeoJsonConverter : JsonConverter<GeoJsonGeometryObject>
{
    public override GeoJsonGeometryObject? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected a JSON object for GeoJSON geometry.");
        }

        using var document = JsonDocument.ParseValue(ref reader);
        if (!document.RootElement.TryGetProperty("type", out JsonElement typeProperty))
        {
            throw new JsonException("Missing 'type' property in GeoJSON object.");
        }

        string? unparsedType = typeProperty.GetString();
        if (!Enum.TryParse(unparsedType, out GeoJsonObjectTypes type))
        {
            throw new JsonException($"Invalid GeoJSON type: {unparsedType}");
        }

        return GeometryGeoJsonObjectFactory.Create(document, type, options);
    }

    public override void Write(Utf8JsonWriter writer, GeoJsonGeometryObject value, JsonSerializerOptions options)
    {
        JsonTypeInfo geometryTypeInfo = value switch
        {
            GeoJsonPoint => options.GetTypeInfo<GeoJsonPoint>(),
            GeoJsonMultiPoint => options.GetTypeInfo<GeoJsonMultiPoint>(),
            GeoJsonLineString => options.GetTypeInfo<GeoJsonLineString>(),
            GeoJsonMultiLineString => options.GetTypeInfo<GeoJsonMultiLineString>(),
            GeoJsonPolygon => options.GetTypeInfo<GeoJsonPolygon>(),
            GeoJsonMultiPolygon => options.GetTypeInfo<GeoJsonMultiPolygon>(),
            GeoJsonGeometryCollection => options.GetTypeInfo<GeoJsonGeometryCollection>(),
            _ => throw new NotSupportedException($"The geometry type '{value.GetType().Name}' is not supported for serialization.")
        };

        JsonSerializer.Serialize(writer, value, geometryTypeInfo);
    }
}

internal static class GeometryGeoJsonObjectFactory
{
    public static GeoJsonGeometryObject? Create(JsonDocument document, GeoJsonObjectTypes type, JsonSerializerOptions options)
    {
        JsonTypeInfo geometryTypeInfo = type switch
        {
            GeoJsonObjectTypes.Point => options.GetTypeInfo<GeoJsonPoint>(),
            GeoJsonObjectTypes.MultiPoint => options.GetTypeInfo<GeoJsonMultiPoint>(),
            GeoJsonObjectTypes.LineString => options.GetTypeInfo<GeoJsonLineString>(),
            GeoJsonObjectTypes.MultiLineString => options.GetTypeInfo<GeoJsonMultiLineString>(),
            GeoJsonObjectTypes.Polygon => options.GetTypeInfo<GeoJsonPolygon>(),
            GeoJsonObjectTypes.MultiPolygon => options.GetTypeInfo<GeoJsonMultiPolygon>(),
            GeoJsonObjectTypes.GeometryCollection => options.GetTypeInfo<GeoJsonGeometryCollection>(),
            _ => throw new NotSupportedException("The proivded geojson type is not a valid geometry type.")
        };

        return document.Deserialize(geometryTypeInfo) as GeoJsonGeometryObject;
    }
}