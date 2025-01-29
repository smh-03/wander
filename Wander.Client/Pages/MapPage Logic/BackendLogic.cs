using Microsoft.JSInterop;
using NetTopologySuite.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using Wander.Client.APIs;
using NetTopologySuite.Geometries;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        //*******************************************************************
        public static (double[] start, double[] end) GetLineEndpoints(string geoJson)
        {
            try
            {
                // Parse the GeoJSON
                var geoJsonObject = JsonSerializer.Deserialize<JsonDocument>(geoJson);

                // Ensure the "features" array exists
                if (!geoJsonObject.RootElement.TryGetProperty("features", out var featuresArray) || !featuresArray.EnumerateArray().Any())
                {
                    throw new KeyNotFoundException("The GeoJSON does not contain a 'features' array or it is empty.");
                }

                // Access the first feature
                var firstFeature = featuresArray.EnumerateArray().First();

                // Validate the "geometry" property in the feature
                if (!firstFeature.TryGetProperty("geometry", out var geometry))
                {
                    throw new KeyNotFoundException("The 'geometry' object is missing in the first feature.");
                }

                // Ensure the geometry is a LineString
                if (geometry.GetProperty("type").GetString() != "LineString")
                {
                    throw new InvalidOperationException("The 'geometry.type' must be 'LineString' in the first feature.");
                }

                // Validate the "coordinates" property
                if (!geometry.TryGetProperty("coordinates", out var coordinatesArray))
                {
                    throw new KeyNotFoundException("The 'coordinates' array is missing in the geometry object.");
                }

                // Extract the first and last coordinates
                var coordinates = coordinatesArray.EnumerateArray();
                var start = coordinates.First().EnumerateArray().Select(c => c.GetDouble()).ToArray();
                var end = coordinates.Last().EnumerateArray().Select(c => c.GetDouble()).ToArray();

                return (start, end);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to extract endpoints from GeoJSON: {ex.Message}", ex);
            }
        }

        //*******************************************************************
        public string BuildGeoJsonForWay(Way way)
        {
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(way._line).RootElement, // Assuming "Way" is GeoJSON string
                Properties = new Dictionary<string, object>
                {
                    { "osm_id", way._id }
                }
            };

            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { feature }
            };

            // Serialize the FeatureCollection to GeoJSON
            var a = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false // Optionally set true for pretty-print
            });
            return a;
        }

        //*******************************************************************
        public string BuildGeoJsonForWaypoint(Waypoint point)
        {
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(point._point).RootElement,
                Properties = new Dictionary<string, object>
                {
                    { "point_id", point._id }
                }
            };

            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { feature }
            };

            // Serialize the FeatureCollection to GeoJSON
            var a = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false // Optionally set true for pretty-print
            });

            return a;
        }
    }
}
