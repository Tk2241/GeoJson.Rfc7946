using Tk.GeoJson.Rfc7946.Geometry;
using Tk.GeoJson.Rfc7946.Tests;
using Xunit.Sdk;

[assembly: RegisterXunitSerializer(typeof(PositionXunitSerializer), typeof(GeoJsonCoordinate))]
namespace Tk.GeoJson.Rfc7946.Tests;

public sealed class PositionXunitSerializer : XunitSerializer<GeoJsonCoordinate>
{
    public override GeoJsonCoordinate Deserialize(Type type, string serializedValue)
    {
        double[] coordinates = serializedValue[1..^2]
            .Split(',')
            .Select(double.Parse)
            .ToArray();

        return new GeoJsonCoordinate(coordinates[0], coordinates[1], coordinates.Length >= 3 ? coordinates[2] : null);
    }

    public override string Serialize(GeoJsonCoordinate value)
    {
        return value.ToString();
    }
}
