namespace Tk.GeoJson.Rfc7946.Geometry;

public interface ICoordinatesCollection<T> : IReadOnlyList<T>
{
    public int Dimensions { get; }
}
