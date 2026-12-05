using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of LineStrings.
/// </summary>
public class GeoJsonMultiLineString : GeoJsonGeometryObject
{
    public GeoJsonMultiLineString(IList<LineStringCoordinates> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        if (coordinates is ReadOnlyCollection<LineStringCoordinates> readonlyCoordinates)
        {
            Coordinates = readonlyCoordinates;
        }
        else
        {
            Coordinates = new ReadOnlyCollection<LineStringCoordinates>(coordinates);
        }
    }

    [JsonConstructor]
    public GeoJsonMultiLineString(IList<IList<GeoJsonCoordinate>> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        List<LineStringCoordinates> positions = [];
        foreach (IList<GeoJsonCoordinate> lineString in coordinates)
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
