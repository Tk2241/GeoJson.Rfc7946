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

        JsonTypeInfo geometryTypeInfo = GeometryGeoJsonTypeInfoFactory.GetTypeInfo(type, options);
        return (GeoJsonGeometryObject?)document.Deserialize(geometryTypeInfo);
    }

    public override void Write(Utf8JsonWriter writer, GeoJsonGeometryObject value, JsonSerializerOptions options)
    {
        JsonTypeInfo geometryTypeInfo = GeometryGeoJsonTypeInfoFactory.GetTypeInfo(value.Type, options);
        JsonSerializer.Serialize(writer, value, geometryTypeInfo);
    }
}
