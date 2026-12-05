using System.Text.Json;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that is responsible for converting an <see cref="GeometryGeoJsonObject"/> to and from a JSON object that is representing a geometry GeoJSON type.
/// </summary>
public sealed class GeometryGeoJsonConverter : JsonConverter<GeometryGeoJsonObject>
{
    public override GeometryGeoJsonObject? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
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

        return (GeometryGeoJsonObject?)GeometryGeoJsonObjectFactory.Create(document, type, options);
    }

    public override void Write(Utf8JsonWriter writer, GeometryGeoJsonObject value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case GeoJsonPoint point:
                JsonSerializer.Serialize(writer, point, options);
                break;
            case GeoJsonMultiPoint multiPoint:
                JsonSerializer.Serialize(writer, multiPoint, options);
                break;
            case GeoJsonLineString lineString:
                JsonSerializer.Serialize(writer, lineString, options);
                break;
            case GeoJsonMultiLineString multiLineString:
                JsonSerializer.Serialize(writer, multiLineString, options);
                break;
            case GeoJsonPolygon polygon:
                JsonSerializer.Serialize(writer, polygon, options);
                break;
            case GeoJsonMultiPolygon multiPolygon:
                JsonSerializer.Serialize(writer, multiPolygon, options);
                break;
            case GeoJsonGeometryCollection geometryCollection:
                JsonSerializer.Serialize(writer, geometryCollection, options);
                break;
            default:
                throw new NotSupportedException($"The geometry type '{value.GetType().Name}' is not supported for serialization.");
        }
    }
}

internal static class GeometryGeoJsonObjectFactory
{
    public static IGeoJsonGeometry? Create(JsonDocument document, GeoJsonObjectTypes type, JsonSerializerOptions options)
    {
        JsonElement root = document.RootElement;
        return type switch
        {
            GeoJsonObjectTypes.Point => root.Deserialize<GeoJsonPoint>(options),
            GeoJsonObjectTypes.MultiPoint => root.Deserialize<GeoJsonMultiPoint>(options),
            GeoJsonObjectTypes.LineString => root.Deserialize<GeoJsonLineString>(options),
            GeoJsonObjectTypes.MultiLineString => root.Deserialize<GeoJsonMultiLineString>(options),
            GeoJsonObjectTypes.Polygon => root.Deserialize<GeoJsonPolygon>(options),
            GeoJsonObjectTypes.MultiPolygon => root.Deserialize<GeoJsonMultiPolygon>(options),
            GeoJsonObjectTypes.GeometryCollection => root.Deserialize<GeoJsonGeometryCollection>(options),
            _ => throw new NotSupportedException("The proivded geojson type is not a valid geometry type.")
        };
    }
}