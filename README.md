# Tk.GeoJson.Rfc7946
---
This package provides types to model GeoJSON based on [RFC 7946](https://datatracker.ietf.org/doc/html/rfc7946) using System.Text.Json.

## Usage
There are several types in this package that represents each of the GeoJSON types defined in the spec.
Each type inherits from `GeoJsonObject` that provides the common json properties shared by all GeoJSON types.

In addition to the standard types, this package also provides additonal types to used to construct these objects.

| Class | Description |
| --- | --- |
| `Position` | A struct that represents a position array in a geometry. |
| `BoundingBox` | A custom readonly collection type that represents a bounding box array. |
| `LineStringCoordinates` | A readonly collection type that models a linestring array for a LineString or MultiLineString type. This will be a list of `Position` instances. |
| `LinearRingCoordinates` | A readonly collection type that models a linear ring used as components for a Polygon. This class inherits `LineStringCoordinates`. |
| `PolygonCoordinates` | A readonly collection type that models a polygon used for Polygon and MultiPolygon. This will be a list of `LinearRingCoordinates`. |
| `IGeoJsonGeometry` | An interface used by all standard GeoJSON geometry types. You can use this interface if you choose to use a union to represent a list of possible geometries. |

### Geometry

The RFC standard supports 7 different geometry types:

| GeoJSON type | C# Class |
| :---: | :---: |
| `"Point"` | `Point` |
| `"MultiPoint"` | `MultiPoint` |
| `"LineString"` | `LineString` |
| `"MultiLineString"` | `MultiLineString` |
| `"Polygon"` | `Polygon` |
| `"MultiPolygon"` | `MultiPolygon` |
| `"GeometryCollection"` | `GeometryCollection` |

Each class inherits `GeometryGeoJsonObject` which is derived from `GeoJsonObject`, and implements `IGeoJsonGeometry`.

### Features

The RFC standard also provides types to represent spacially bound data.

| GeoJSON Type | C# Class |
| :---: | :---: |
| `"Feature"` | `Feature<TGeometry, TProperties>`, `Feature<TProperties>`, `Feature` |
| `"FeatureCollection"` | `FeatureCollection<TFeatureGeometry, TFeatureProperties>`, `FeatureCollection<TFeatureProperties>`, `FeatureCollection` |


### Union types
This package also supports using union types for geometries like so.

```csharp
public union PointOrLine(Point, LineString) : IGeoJsonGeometry
{
	public GeoJsonObjectTypes Type => ((GeometryGeoJsonObject)Value).Type;
}
```

You also need to register `GeometryUnionTypesClassifierFactory` either to `JsonSerializerOptions`, `[JsonSourceGeneratedOptions]`, or by applying `[JsonUnion]` to the union type.