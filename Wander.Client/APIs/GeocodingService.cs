using System.Net.Http.Json;

namespace Wander.Client.APIs
{
    // This class intializes the geocoding service
    // This allows for searching by location name
    public class GeocodingService
    {
        private readonly HttpClient _httpClient;

        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(float Lat, float Lon)?> GetCoordinates(string location)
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

        // Holds the Lat/lon pair of the result
        // TODO: find out why this doesn't work with the LatLng class
        private class NominatimResult
        {
            public float Lat { get; set; }
            public float Lon { get; set; }
        }
    }

}
