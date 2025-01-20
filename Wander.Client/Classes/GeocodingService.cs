using System.Net.Http.Json;

namespace Wander.Client.Classes
{
    public class GeocodingService
    {
        private readonly HttpClient _httpClient;

        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(double Lat, double Lon)?> GetCoordinates(string location)
        {
                var url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(location)}";
                var response = await _httpClient.GetFromJsonAsync<List<NominatimResult>>(url);
                if (response != null && response.Count > 0)
                {
                    var firstResult = response[0];
                    return (firstResult.Lat, firstResult.Lon);
                }
            return null;
        }

        private class NominatimResult
        {
            public double Lat { get; set; }
            public double Lon { get; set; }
        }
    }

}
