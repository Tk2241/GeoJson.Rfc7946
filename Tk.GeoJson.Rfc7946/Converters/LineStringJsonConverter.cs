using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that maps linestring arrays to <see cref="LineStringCoordinates"/> or <see cref="LinearRingCoordinates"/>.
/// </summary>
public sealed class LineStringJsonConverter : JsonConverter<LineStringCoordinates>
{
    public override LineStringCoordinates? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonTypeInfo<GeoJsonCoordinates[]> coordinatesTypeInfo = options.GetTypeInfo<GeoJsonCoordinates[]>();
        GeoJsonCoordinates[] coordinates = JsonSerializer.Deserialize(ref reader, coordinatesTypeInfo)
            ?? throw new JsonException("Epected coordinate array, got null instead.");

        try
        {
            if (coordinates[0] == coordinates[^1] && coordinates.Length >= 4)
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
        foreach (GeoJsonCoordinates coordinate in value)
        {
            coordsConverter.Write(writer, coordinate, options);
        }

        writer.WriteEndArray();
    }
}
