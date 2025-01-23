using System.Net.Http.Json;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Text.Json.Serialization;

namespace Wander.Client.APIs
{
    public class WaypointService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        //******************************************************************************
        // Constructor that injects HttpClient and configures JSON serializer options.
        public WaypointService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //******************************************************************************
        // Fetches a list of ways from the API.
        public async Task<List<Waypoint>> GetPointsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Waypoint>>("api/waypoints/");
        }

        //******************************************************************************
        public async Task PostPointAsync(Waypoint newPoint)
        {
            await _httpClient.PostAsJsonAsync("api/waypoints/", newPoint);
        }
    }
}