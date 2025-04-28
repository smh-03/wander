using LeafletForBlazor.RealTime.polygons;
using Microsoft.JSInterop;
using Wander.Client.Classes;
using Wander.Shared.Models;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        private List<Trail> _searchResults = new List<Trail>();
        private double? _userLatitude;
        private double? _userLongitude;

        private async Task GetUserLocation()
        {
            try
            {
                var position = await _module.InvokeAsync<Wander.Client.Classes.LatLng>("getCurrentPosition");
                _userLatitude = position.Lat;
                _userLongitude = position.Lng;
                Console.WriteLine($"User location: {_userLatitude}, {_userLongitude}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to get user location: {ex.Message}");
            }
        }
        private void PrintUserLocation()
        {
            if (_userLatitude != null && _userLongitude != null)
            {
                Console.WriteLine($"User location: {_userLatitude}, {_userLongitude}");
            }
            else
            {
                Console.WriteLine("User location not aquired");
            }
        }

        private async Task SearchAsync()
        {
            try
            {
                Console.WriteLine("Calling search {0} {1} {2}", _search_name, _search_min_len, _search_max_len);
                _searchResults = await wayservice.SearchTrailsAsync(
                    _search_name,
                    _search_min_len,
                    _search_max_len);
                Console.WriteLine("Search returned {0} results", _searchResults.Count);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Searching {0}", e.Message);
            }
        }
    }
}
