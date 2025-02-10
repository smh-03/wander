using System.Text.Json.Serialization;
using System.Text.Json;

namespace Wander.Client.Classes
{
    // Collection of features, useful for when we need a bulk amount of geojsons
    public class GeoJsonFeatureCollection
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "FeatureCollection";
        [JsonPropertyName("features")]
        public List<GeoJsonFeature> Features { get; set; } = new();
    }

    // This is the type required to be able to add geojsons to leaflet map
    public class GeoJsonFeature
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "Feature";
        [JsonPropertyName("geometry")]
        public JsonElement Geometry { get; set; } // Assuming the geometry comes as a valid JSON string
        [JsonPropertyName("properties")]
        public Dictionary<string, object> Properties { get; set; } = new();
    }
}
