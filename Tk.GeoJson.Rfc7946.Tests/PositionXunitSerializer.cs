using Tk.GeoJson.Rfc7946.Geometry;
using Tk.GeoJson.Rfc7946.Tests;
using Xunit.Sdk;

[assembly: RegisterXunitSerializer(typeof(PositionXunitSerializer), typeof(GeoJsonCoordinates))]
namespace Tk.GeoJson.Rfc7946.Tests;

public sealed class PositionXunitSerializer : XunitSerializer<GeoJsonCoordinates>
{
    public override GeoJsonCoordinates Deserialize(Type type, string serializedValue)
    {
        double[] coordinates = serializedValue[1..^2]
            .Split(',')
            .Select(double.Parse)
            .ToArray();

        return new GeoJsonCoordinates(coordinates[0], coordinates[1], coordinates.Length >= 3 ? coordinates[2] : null);
    }

    public override string Serialize(GeoJsonCoordinates value)
    {
        return value.ToString();
    }
}
