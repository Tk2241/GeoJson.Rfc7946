using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Converters;

/// <summary>
/// A <see cref="JsonConverter"/> that is responsible for converting a <see cref="GeoJsonCoordinate"/> to and from a JSON array.
/// </summary>
public sealed class GeoJsonCoordinateJsonConverter : JsonConverter<GeoJsonCoordinate>
{
    private const int LatitudeIndex = 1;
    private const int LongitudeIndex = 0;
    private const int AltitudeIndex = 2;

    public override GeoJsonCoordinate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Expected array for Position.");
        }
        
        Span<double?> position = stackalloc double?[3];

        for (int i = 0; reader.Read() && reader.TokenType != JsonTokenType.EndArray; i++)
        {
            if (reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException("A value in position array is not a number.");
            }
            else if (i > position.Length)
            {
                continue;
            }

            position[i] = reader.GetDouble();
        }

        return new GeoJsonCoordinate(
            Longitude: position[0] ?? throw new JsonException("Expected at least two elements in Position array."), 
            Latitude: position[1] ?? throw new JsonException("Expected at least two elements in Position array."), 
            Altitude: position[2]);
    }

    public override void Write(Utf8JsonWriter writer, GeoJsonCoordinate value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Longitude);
        writer.WriteNumberValue(value.Latitude);

        if (value.Altitude != null)
        {
            writer.WriteNumberValue(value.Altitude.Value);
        }

        writer.WriteEndArray();
    }
}
