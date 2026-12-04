using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of LineStrings.
/// </summary>
public class MultiLineString : GeometryGeoJsonObject
{
    public MultiLineString(IReadOnlyList<LineStringCoordinates> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        Coordinates = coordinates;
    }

    [JsonConstructor]
    public MultiLineString(IList<IList<Position>> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        List<LineStringCoordinates> positions = [];
        foreach (IList<Position> lineString in coordinates)
        {
            positions.Add(new LineStringCoordinates(lineString));
        }

        Coordinates = positions;
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.MultiLineString;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "MultiLineString" type, it will contain an array of LineString arrays.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public IReadOnlyList<LineStringCoordinates> Coordinates { get; }
}
