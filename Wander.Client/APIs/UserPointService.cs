using System.Net.Http.Json;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Text.Json.Serialization;

#nullable disable

namespace Wander.Client.APIs
{
    public class UserPointService
    {
        private readonly HttpClient _httpClient;

        //******************************************************************************
        // Constructor that injects HttpClient and configures JSON serializer options.
        public UserPointService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //******************************************************************************
        // Fetches a list of points from the API.
        public async Task<List<UserPoint>> GetPointsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<UserPoint>>("api/userpoint/");
        }

        //******************************************************************************
        // Sends point through the API
        public async Task PostPointAsync(UserPoint newPoint)
        {
            await _httpClient.PostAsJsonAsync("api/userpoint/", newPoint);
        }
    }
}