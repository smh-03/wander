using System.Text.Json.Serialization;
using System.Text.Json;

namespace Wander.Client.Classes
{
    public class GeoJsonFeatureCollection
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "FeatureCollection";
        [JsonPropertyName("features")]
        public List<GeoJsonFeature> Features { get; set; } = new();
    }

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
