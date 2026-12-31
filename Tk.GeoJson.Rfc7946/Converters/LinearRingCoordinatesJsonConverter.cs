using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

public sealed class LinearRingCoordinatesJsonConverter : JsonConverter<LinearRingCoordinates>
{
    public override LinearRingCoordinates? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonTypeInfo<GeoJsonCoordinates[]> coordinatesTypeInfo = options.GetTypeInfo<GeoJsonCoordinates[]>();
        GeoJsonCoordinates[] coordinates = JsonSerializer.Deserialize(ref reader, coordinatesTypeInfo)
            ?? throw new JsonException("Epected coordinate array, got null instead.");

        try
        {
            return new LinearRingCoordinates(coordinates);
        }
        catch (ArgumentException ex)
        {
            throw new JsonException(null, ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, LinearRingCoordinates value, JsonSerializerOptions options)
    {
        GeoJsonCoordinateJsonConverter coordsConverter = new();

        writer.WriteStartArray();
        foreach (GeoJsonCoordinates coordinate in value)
        {
            coordsConverter.Write(writer, coordinate, options);
        }

        writer.WriteEndArray();

    }
}
