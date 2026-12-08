using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.GeoJson.Rfc7946.Converters;

internal static class JsonSerializerOptionsExtensions
{
    public static JsonTypeInfo GetTypeInfo(this JsonSerializerOptions options, GeoJsonObjectTypes type)
    {
        return type switch
        {
            GeoJsonObjectTypes.Point => options.GetTypeInfo<GeoJsonPoint>(),
            GeoJsonObjectTypes.MultiPoint => options.GetTypeInfo<GeoJsonMultiPoint>(),
            GeoJsonObjectTypes.LineString => options.GetTypeInfo<GeoJsonLineString>(),
            GeoJsonObjectTypes.MultiLineString => options.GetTypeInfo<GeoJsonMultiLineString>(),
            GeoJsonObjectTypes.Polygon => options.GetTypeInfo<GeoJsonPolygon>(),
            GeoJsonObjectTypes.MultiPolygon => options.GetTypeInfo<GeoJsonMultiPolygon>(),
            GeoJsonObjectTypes.GeometryCollection => options.GetTypeInfo<GeoJsonGeometryCollection>(),
            _ => throw new NotSupportedException("The proivded geojson type is not a valid geometry type.")
        };

    }
}