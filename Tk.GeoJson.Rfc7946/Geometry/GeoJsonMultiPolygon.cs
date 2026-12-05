using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Tk.GeoJson.Rfc7946.Geometry;

/// <summary>
/// A geometry GeoJSON type representing a collection of polygons.
/// </summary>
public class GeoJsonMultiPolygon : GeoJsonGeometryObject
{
    public GeoJsonMultiPolygon(IList<PolygonCoordinates> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        if (coordinates is ReadOnlyCollection<PolygonCoordinates> polygons)
        {
            Coordinates = polygons;
        }
        else
        {
            Coordinates = new ReadOnlyCollection<PolygonCoordinates>(coordinates);
        }
    }

    [JsonConstructor]
    public GeoJsonMultiPolygon(IList<IList<IList<GeoJsonCoordinate>>> coordinates, BoundingBox? bbox = null) : base(bbox)
    {
        List<PolygonCoordinates> multiPolygon = [];
        foreach (IList<IList<GeoJsonCoordinate>> polygon in coordinates)
        {
            List<LinearRingCoordinates> polygonCoordinates = [];
            foreach (IList<GeoJsonCoordinate> linearRing in polygon)
            {
                polygonCoordinates.Add(new LinearRingCoordinates(linearRing));
            }

            multiPolygon.Add(new PolygonCoordinates(polygonCoordinates));
        }

        Coordinates = new ReadOnlyCollection<PolygonCoordinates>(multiPolygon);
    }

    [JsonPropertyName("type")]
    public sealed override GeoJsonObjectTypes Type => GeoJsonObjectTypes.MultiPolygon;

    /// <summary>
    /// Represents the "coordinates" property in a GeoJSON geometry object. For a "MultiPolygon" type, it will contain an array of polygons.
    /// </summary>
    [JsonPropertyName("coordinates")]
    [JsonPropertyOrder(2)]
    public IReadOnlyList<PolygonCoordinates> Coordinates { get; }
}
