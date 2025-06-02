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
        // Returns all ways within paramaterized bounds
        public async Task<List<TrailSegment>> GetWaysBoundedAsync(Bounds bounds)
        {                                                                
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>(
                $"api/trailsegment/bounded?sw_lng={bounds.SouthWest.Lng}&sw_lat={bounds.SouthWest.Lat}" +
                $"&ne_lng={bounds.NorthEast.Lng}&ne_lat={bounds.NorthEast.Lat}");
        }

        //*******************************************************************
        // Returns all ways crossing given geometry id
        public async Task<List<TrailSegment>> GetWaysCrossingAsync(int wayId)
        {
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>(
                $"api/trailsegment/crossing?wayId={wayId}");
        }

        //*******************************************************************
        // Returns trails in plot id
        public async Task<List<TrailSegment>> GetPlotTrailsAsync(int plotId)
        {
            return await _httpClient.GetFromJsonAsync<List<TrailSegment>>(
                $"api/trailsegment/customPlot?plotId={plotId}");
        }

        //*******************************************************************
        // Fetches a specific way by ID from the API.
        public async Task<TrailSegment> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<TrailSegment>($"api/trailsegment/{id}");
        }

        //*******************************************************************
        // Sends a POST request to add a new way to the API.
        public async Task AddWayAsync(Trail _trail, List<TrailSegment> _way, int _user)
        {
            TrailRequest request = new TrailRequest
            {
                trail = _trail,
                way = _way,
                userid = _user
            };

            await _httpClient.PostAsJsonAsync("api/trailsegment", request);
        }

        public async Task<List<TrailDto>> GetTrailsAsync(int userid)
        {
            return await _httpClient.GetFromJsonAsync<List<TrailDto>>($"api/trailsegment/user?userid={userid}");
        }

        public async Task<string> GetTrailName(int userid, int trailid)
        {
            return await _httpClient.GetFromJsonAsync<string>($"api/trail/name?userid={userid}&trailid={trailid}");
        }

        public async Task RenameTrail(int trailid, string name)
        {
            await _httpClient.PostAsJsonAsync($"api/trail/rename?trailid={trailid}&name={name}", new { });
        }

        public async Task DeleteTrail(int trailid, int userid)
        {
            await _httpClient.PostAsJsonAsync($"api/trail/delete?trailid={trailid}&userid={userid}", new { });
        }

        public async Task<Trail> GetTrail(int trailid)
        {
            return await _httpClient.GetFromJsonAsync<Trail>($"api/trail/{trailid}");
        }

        public async Task EditTrail(int trailid, Trail _trail, List<TrailSegment> _segs)
        {
            TrailRequest request = new TrailRequest
            {
                trail = _trail,
                way = _segs,
            };

            await _httpClient.PostAsJsonAsync($"api/trailsegment/edit?trailid={trailid}", request);
        }

        public async Task<List<Trail>> SearchTrailsAsync(string? name, double? min, double? max, double? distance, double? lat, double? lng, double? height)
        {
            var url = $"api/trailsegment/search?name={Uri.EscapeDataString(name ?? "")}&minLen={min}&maxLen={max}&distance={distance}&lat={lat}&lng={lng}&height={height}";
            return await _httpClient.GetFromJsonAsync<List<Trail>>(url) ?? new();
        }

        public async Task<Dictionary<int, string?>> GetTrailNamesAsync(List<int> trailIds)
        {
            var response = await _httpClient.PostAsJsonAsync("api/trail/getNames", trailIds);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Dictionary<int, string>>();
            }
            else
            {
                throw new Exception("Failed to fetch trail names.");
            }
        }
    }
}