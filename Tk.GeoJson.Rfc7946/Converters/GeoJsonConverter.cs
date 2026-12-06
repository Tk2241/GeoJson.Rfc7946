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

        return geoJsonType switch
        {
            GeoJsonObjectTypes.Feature => document.RootElement
                .Deserialize<GeoJsonFeature>(options),
            GeoJsonObjectTypes.FeatureCollection => document.RootElement
                .Deserialize<GeoJsonFeatureCollection>(options),
            _ => GeometryGeoJsonObjectFactory.Create(document, geoJsonType, options),
        };
    }

    public override void Write(Utf8JsonWriter writer, GeoJsonObject value, JsonSerializerOptions options)
    {
        Type valueType = value.GetType();
        if (IsFeatureType(valueType) || value is GeoJsonGeometryObject)
        {
            JsonTypeInfo info = options.GetTypeInfo(valueType);
            JsonSerializer.Serialize(writer, value, info);
        }
        else
        {
            throw new NotSupportedException($"The GeoJSON type '{valueType.Name}' is not supported for serialization.");
        }
    }

    private static bool IsFeatureType(Type type)
    {
        if (!type.IsGenericType)
        {
            return false;
        }

        
        for (Type currentType = type; type.BaseType != null; currentType = currentType.BaseType!)
        {
            Type genericDefinition = currentType.GetGenericTypeDefinition();
            if (genericDefinition == typeof(GeoJsonFeature<,>) 
                || genericDefinition == typeof(GeoJsonFeatureCollection<,,>))
            {
                return true;
            }
        }

        return false;
    }
}
