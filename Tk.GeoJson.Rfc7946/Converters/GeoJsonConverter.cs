using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Features;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that is responsible for converting a <see cref="GeoJsonObject"/> to and from a JSON object representing its underlying GeoJSON type.
/// </summary>
public sealed class GeoJsonConverter : JsonConverter<GeoJsonObject>
{
    public override GeoJsonObject? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected a JSON object for GeoJSON.");
        }

        using var document = JsonDocument.ParseValue(ref reader);
        if (!document.RootElement.TryGetProperty("type", out JsonElement typeProperty))
        {
            throw new JsonException("Missing 'type' property in GeoJSON object.");
        }

        string? unparsedType = typeProperty.GetString();
        if (!Enum.TryParse(unparsedType, out GeoJsonObjectTypes geoJsonType))
        {
            throw new JsonException($"Invalid GeoJSON type: {unparsedType}");
        }

        JsonTypeInfo geoJsonTypeInfo = geoJsonType switch
        {
            GeoJsonObjectTypes.Feature => options.GetTypeInfo<GeoJsonFeature>(),
            GeoJsonObjectTypes.FeatureCollection => options.GetTypeInfo<GeoJsonFeatureCollection>(),
            _ => GeometryGeoJsonTypeInfoFactory.GetTypeInfo(geoJsonType, options),
        };

        return (GeoJsonObject?)document.Deserialize(geoJsonTypeInfo);
    }

    public override void Write(Utf8JsonWriter writer, GeoJsonObject value, JsonSerializerOptions options)
    {
        Type valueType = value.GetType();
        if (value is GeoJsonGeometryObject || IsFeatureType(valueType))
        {
            JsonTypeInfo info = options.GetTypeInfo(valueType);
            JsonSerializer.Serialize(writer, value, info);
        }
        else
        {
            throw new NotSupportedException($"The GeoJSON type '{valueType.Name}' is not supported for serialization.");
        }
    }

    private bool IsFeatureType(Type type)
    {        
        for (Type? current = type; current != null && current != Type; current = current.BaseType)
        {
            if (!current.IsGenericType)
            {
                continue;
            }

            Type genericDefinition = current.GetGenericTypeDefinition();
            if (genericDefinition == typeof(GeoJsonFeature<,>) || genericDefinition == typeof(GeoJsonFeatureCollection<,,>))
            {
                return true;
            }
        }

        return false;
    }
}
