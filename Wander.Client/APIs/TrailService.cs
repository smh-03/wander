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

        public async Task<List<Trail>> GetTrailNameMapAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/trail/names");
                if (response.IsSuccessStatusCode)
                {
                    var trailNames = await response.Content.ReadFromJsonAsync<List<Trail>>();
                    return trailNames ?? new List<Trail>(); // Return an empty list if null
                }
                else
                {
                    Console.WriteLine($"Error fetching trail names: {response.StatusCode}");
                    return new List<Trail>(); // Return an empty list on error
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                return new List<Trail>(); // Return an empty list on exception
            }
        }

    }
}