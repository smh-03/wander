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

namespace Wander.Client.APIs
{
    public class WayService
    {
        private readonly HttpClient _httpClient;

        //*******************************************************************
        // Constructor that injects HttpClient and configures JSON serializer options.
        public WayService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //*******************************************************************
        // Fetches a list of ways from the API.
        public async Task<List<Way>> GetWaysAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Way>>("api/ways/");
        }

        //*******************************************************************
        //  Returns all ways within paramaterized bounds
        public async Task<List<Way>> GetWaysBoundedAsync(Bounds bounds)
        {                                                                
            return await _httpClient.GetFromJsonAsync<List<Way>>(
                $"api/ways/bounded?sw_lng={bounds.SouthWest.Lng}&sw_lat={bounds.SouthWest.Lat}" +
                $"&ne_lng={bounds.NorthEast.Lng}&ne_lat={bounds.NorthEast.Lat}");
        }

        //*******************************************************************
        //  Returns all ways crossing given geometry id
        public async Task<List<Way>> GetWaysCrossingAsync(int wayId)
        {
            return await _httpClient.GetFromJsonAsync<List<Way>>(
                $"api/ways/crossing?wayId={wayId}");
        }

        //*******************************************************************
        // Fetches a specific way by ID from the API.
        public async Task<Way> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Way>($"api/ways/{id}");
        }

        //*******************************************************************
        // Sends a POST request to add a new way to the API.
        public async Task AddWayAsync(Way way)
        {
            await _httpClient.PostAsJsonAsync("api/ways", way);
        }

        //*******************************************************************
        // Sends a PUT request to update an existing way by ID.
        public async Task UpdateWayAsync(int id, Way way)
        {
            await _httpClient.PutAsJsonAsync($"api/ways/{id}", way);
        }

        //*******************************************************************
        // Sends a DELETE request to remove a way by ID.
        public async Task DeleteWayAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/ways/{id}");
        }
    }
}