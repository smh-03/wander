using LeafletForBlazor.RealTime.polygons;
using Microsoft.AspNetCore.Components.Web;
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
            StateHasChanged();
        }
        private void PrintUserLocation()
        {
            if (_userLatitude != null && _userLongitude != null)
            {
                Console.WriteLine($"User location: {_userLatitude}, {_userLongitude}");
                Console.WriteLine("distance: {0}", _search_distance);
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
                double? minLen = _search_min_len;
                double? maxLen = _search_max_len;
                double? height = _search_elevation;

                // Convert to km if using miles
                if (!useMetric)
                {
                    minLen = minLen.HasValue ? MilesToKm(minLen.Value) : null;
                    maxLen = maxLen.HasValue ? MilesToKm(maxLen.Value) : null;
                    height = height.HasValue ? FtToM(height.Value) : null;
                }

                _searchResults.Clear();
                _searchResults = await wayservice.SearchTrailsAsync(
                    _search_name,
                    minLen,
                    maxLen,
                    _search_distance > 0 ? _search_distance : null,
                    _search_distance > 0 ? _userLatitude : null,
                    _search_distance > 0 ? _userLongitude : null,
                    _search_elevation > 0 ? _search_elevation : null);

                // Convert results to miles if needed
                if (!useMetric)
                {
                    foreach (var trail in _searchResults)
                    {
                        trail.TrailLength = KmToMiles(trail.TrailLength);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Searching {0}", e.Message);
            }
        }


        private async Task HandleKeyPress(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                //_search_name = e.Value;
                await SearchAsync();
            }
        }

        private void ToggleUnits(bool metric)
        {
            if (useMetric != metric)
            {
                useMetric = metric;

                // Convert existing search input values
                if (_search_min_len.HasValue)
                {
                    _search_min_len = useMetric
                        ? MilesToKm(_search_min_len.Value)
                        : KmToMiles(_search_min_len.Value);
                }

                if (_search_max_len.HasValue)
                {
                    _search_max_len = useMetric
                        ? MilesToKm(_search_max_len.Value)
                        : KmToMiles(_search_max_len.Value);
                }

                if (_search_max_len.HasValue)
                {
                    _search_max_len = useMetric
                        ? FtToM(_search_max_len.Value)
                        : MToFt(_search_max_len.Value);
                }

                // Convert existing search results
                if (_searchResults.Any())
                {
                    foreach (var trail in _searchResults)
                    {
                        trail.TrailLength = useMetric
                            ? MilesToKm(trail.TrailLength)
                            : KmToMiles(trail.TrailLength);
                    }
                }

                // Trigger a UI refresh
                StateHasChanged();
            }
        }

    }
}
