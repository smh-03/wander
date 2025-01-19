using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Collections;


namespace Wander.Client.Classes
{
    public class UserService
    {
        private readonly HttpClient _httpClient;

        // Constructor that injects HttpClient for API communication.
        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        // Fetches a list of users from the API.
        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("api/users");
        }
        // Fetches a specific user by ID from the API.
        public async Task<User> GetUserAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/users/{id}");
        }
        // Sends a POST request to add a new user to the API.
        public async Task AddUserAsync(User user)
        {
            await _httpClient.PostAsJsonAsync("api/users", user);
        }
        // Sends a PUT request to update an existing user by ID.
        public async Task UpdateUserAsync(int id, User user)
        {
            await _httpClient.PutAsJsonAsync($"api/users/{id}", user);
        }
        // Sends a DELETE request to remove a user by ID.
        public async Task DeleteUserAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/users/{id}");
        }
    }

    public class WayService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;
        // Constructor that injects HttpClient and configures JSON serializer options.
        public WayService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        // Fetches a list of ways from the API.
        public async Task<List<Way>> GetWaysAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Way>>("api/ways/");
        }
        // Fetches a specific way by ID from the API.
        public async Task<Way> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Way>($"api/ways/{id}");
        }
        // Sends a POST request to add a new way to the API.
        public async Task AddWayAsync(Way way)
        {
            await _httpClient.PostAsJsonAsync("api/ways", way);
        }
        // Sends a PUT request to update an existing way by ID.
        public async Task UpdateWayAsync(int id, Way way)
        {
            await _httpClient.PutAsJsonAsync($"api/ways/{id}", way);
        }
        // Sends a DELETE request to remove a way by ID.
        public async Task DeleteWayAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/ways/{id}");
        }


        public string BuildGeoJsonForWay(Way way)
        {
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(way.Line).RootElement, // Assuming "Way" is GeoJSON string
                Properties = new Dictionary<string, object>
                {
                    { "osm_id", way.Id }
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

    public class WaypointService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;
        // Constructor that injects HttpClient and configures JSON serializer options.
        public WaypointService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        // Fetches a list of ways from the API.
        public async Task<List<Waypoint>> GetPointsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Waypoint>>("api/waypoints/");
        }

        public async Task PostPointAsync(Waypoint newPoint)
        {
            await _httpClient.PostAsJsonAsync("api/waypoints/", newPoint);
        }

        public string BuildGeoJsonForWaypoint(Waypoint waypoint)
        {
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(waypoint._point).RootElement,
                Properties = new Dictionary<string, object>
                {
                    { "point_id", waypoint._Id }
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