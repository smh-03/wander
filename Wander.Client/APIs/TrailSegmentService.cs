using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Wander.Shared.Models;
using Wander.Client.Classes;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Collections;
using static Wander.Client.Pages.MapPage;
using System.Diagnostics;

#nullable disable

namespace Wander.Client.APIs
{
    public class TrailSegmentService
    {
        private readonly HttpClient _httpClient;

        //*******************************************************************
        // Constructor that injects HttpClient and configures JSON serializer options.
        public TrailSegmentService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //*******************************************************************
        // Fetches a list of ways from the API.
        public async Task<List<TrailSegment>> GetWaysAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>("api/trailsegment/");
        }

        //*******************************************************************
        //  Returns all ways within paramaterized bounds
        public async Task<List<TrailSegment>> GetWaysBoundedAsync(Bounds bounds)
        {                                                                
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>(
                $"api/trailsegment/bounded?sw_lng={bounds.SouthWest.Lng}&sw_lat={bounds.SouthWest.Lat}" +
                $"&ne_lng={bounds.NorthEast.Lng}&ne_lat={bounds.NorthEast.Lat}");
        }

        //*******************************************************************
        //  Returns all ways crossing given geometry id
        public async Task<List<TrailSegment>> GetWaysCrossingAsync(int wayId)
        {
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>(
                $"api/trailsegment/crossing?wayId={wayId}");
        }

        //*******************************************************************
        // Fetches a specific way by ID from the API.
        public async Task<TrailSegment> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<TrailSegment>($"api/trailsegment/{id}");
        }

        //*******************************************************************
        // Sends a POST request to add a new way to the API.
        public async Task AddWayAsync(Trail _trail, TrailSegment _way, User _user)
        {
            TrailRequest request = new TrailRequest
            {
                trail = _trail,
                way = _way,
                user = _user
            };
            Console.WriteLine(JsonSerializer.Serialize(request));
            Console.WriteLine($"User Salt: {_user.Salt}");

            var response = await _httpClient.PostAsJsonAsync("api/trailsegment", request);
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {errorMessage}");
            }
        }

        //*******************************************************************
        // Sends a PUT request to update an existing way by ID.
        public async Task UpdateWayAsync(int id, TrailSegment way)
        {
            await _httpClient.PutAsJsonAsync($"api/trailsegment/{id}", way);
        }

        //*******************************************************************
        // Sends a DELETE request to remove a way by ID.
        public async Task DeleteWayAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/trailsegment/{id}");
        }
    }
}