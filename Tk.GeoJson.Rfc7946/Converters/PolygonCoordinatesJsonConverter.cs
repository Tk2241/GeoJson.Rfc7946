using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that maps polygon arrays to <see cref="PolygonCoordinates"/>.
/// </summary>
public sealed class PolygonCoordinatesJsonConverter : JsonConverter<PolygonCoordinates>
{
    public override PolygonCoordinates? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonTypeInfo<LinearRingCoordinates[]> polygonTypeInfo = options.GetTypeInfo<LinearRingCoordinates[]>();
        LinearRingCoordinates[] polygon = JsonSerializer.Deserialize(ref reader, polygonTypeInfo)
            ?? throw new JsonException("Expected polygon array, got null instead.");

        return new PolygonCoordinates(polygon);
    }

    public override void Write(Utf8JsonWriter writer, PolygonCoordinates value, JsonSerializerOptions options)
    {
        LineStringJsonConverter converter = new();

        writer.WriteStartArray();
        foreach (LinearRingCoordinates linearRing in value)
        {
            converter.Write(writer, linearRing, options);
        }

        writer.WriteEndArray();
    }
}
