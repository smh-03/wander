using System.Net.Http.Json;
using Wander.Shared.Models;

namespace Wander.Client.APIs
{
    public class TrailService
    {
        private readonly HttpClient _httpClient;

        public TrailService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<Dictionary<int, string>> GetTrailNameMapAsync()
        {
            return await _httpClient.GetFromJsonAsync<Dictionary<int, string>>("api/trail/names");
        }
    }
}