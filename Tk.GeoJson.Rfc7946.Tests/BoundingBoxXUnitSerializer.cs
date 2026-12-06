using System.Buffers;
using System.Text;
using System.Text.Json;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Converters;
using Tk.GeoJson.Rfc7946.Tests;
using Xunit.Sdk;

[assembly: RegisterXunitSerializer(typeof(BoundingBoxXUnitSerializer), typeof(BoundingBox))]

namespace Tk.GeoJson.Rfc7946.Tests;

public sealed class BoundingBoxXUnitSerializer : XunitSerializer<BoundingBox>
{
    public override BoundingBox Deserialize(Type type, string serializedValue)
    {
        ReadOnlySpan<byte> json = Encoding.UTF8.GetBytes(serializedValue);
        Utf8JsonReader reader = new(json);

        BoundingBoxJsonConverter converter = new();
        return converter.Read(ref reader, type, new JsonSerializerOptions());
    }

    public override string Serialize(BoundingBox value)
    {
        ArrayBufferWriter<byte> buffer = new();
        using Utf8JsonWriter jsonWriter = new(buffer);

        BoundingBoxJsonConverter converter = new();
        converter.Write(jsonWriter, value, new JsonSerializerOptions());

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
