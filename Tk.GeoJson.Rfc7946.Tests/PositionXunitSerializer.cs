using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Tests;
using Xunit.Sdk;

[assembly: RegisterXunitSerializer(typeof(PositionXunitSerializer), typeof(Position))]
namespace Tk.GeoJson.Rfc7946.Tests;

public sealed class PositionXunitSerializer : XunitSerializer<Position>
{
    public override Position Deserialize(Type type, string serializedValue)
    {
        double[] coordinates = serializedValue[1..^2]
            .Split(',')
            .Select(double.Parse)
            .ToArray();

        return new Position(coordinates[0], coordinates[1], coordinates.Length >= 3 ? coordinates[2] : null);
    }

    public override string Serialize(Position value)
    {
        return value.ToString();
    }
}
