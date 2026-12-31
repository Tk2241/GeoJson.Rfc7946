using System.Collections;
using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946.Converters;

namespace Tk.GeoJson.Rfc7946.Geometry;

[JsonConverter(typeof(LineStringJsonConverter))]
public class LineStringCoordinates : ICoordinatesCollection<GeoJsonCoordinates>
{
    private readonly IList<GeoJsonCoordinates> _items;

    public LineStringCoordinates(IList<GeoJsonCoordinates> items)
    {
        if (items.Count < 2)
        {
            throw new ArgumentException("A valid LineString must conatin at least 2 positions.");
        }

        _items = items;
        foreach (GeoJsonCoordinates coord in items)
        {
            if (Dimensions == 0)
            {
                Dimensions = coord.Dimensions;
            }
            else if (Dimensions != coord.Dimensions)
            {
                Dimensions = 0;
                break;
            }
        }
    }

    public GeoJsonCoordinates this[int index] => _items[index];
    public int Count => _items.Count;

    public int Dimensions { get; }

    public IEnumerator<GeoJsonCoordinates> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}