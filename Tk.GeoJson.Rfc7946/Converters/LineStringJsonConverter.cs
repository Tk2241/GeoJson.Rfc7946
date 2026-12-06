using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that maps linestring arrays to <see cref="LineStringCoordinates"/> or <see cref="LinearRingCoordinates"/>.
/// </summary>
public sealed class LineStringJsonConverter : JsonConverter<LineStringCoordinates>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return base.CanConvert(typeToConvert) || typeToConvert == typeof(LinearRingCoordinates);
    }

    public override LineStringCoordinates? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        GeoJsonCoordinate[] coordinates = JsonSerializer.Deserialize<GeoJsonCoordinate[]>(ref reader, options)
            ?? throw new JsonException("Epected coordinate array, got null instead.");

        try
        {
            if (typeToConvert == typeof(LinearRingCoordinates))
            {
                return new LinearRingCoordinates(coordinates);
            }
            else
            {
                return new LineStringCoordinates(coordinates);
            }
        }
        catch (ArgumentException ex)
        {
            throw new JsonException(null, ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, LineStringCoordinates value, JsonSerializerOptions options)
    {
        GeoJsonCoordinateJsonConverter coordsConverter = new();

        writer.WriteStartArray();
        foreach (GeoJsonCoordinate coordinate in value)
        {
            coordsConverter.Write(writer, coordinate, options);
        }

        writer.WriteEndArray();
    }
}
