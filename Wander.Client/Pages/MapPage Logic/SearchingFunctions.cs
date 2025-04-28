using LeafletForBlazor.RealTime.polygons;
using Microsoft.JSInterop;
using Wander.Client.Classes;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        private double? userLatitude;
        private double? userLongitude;

        private async Task GetUserLocation()
        {
            if (userLatitude != null)
            {
                Console.WriteLine($"User location: {userLatitude}, {userLongitude}");
            }
            else
            {
                try
                {
                    var position = await _module.InvokeAsync<Wander.Client.Classes.LatLng>("getCurrentPosition");
                    userLatitude = position.Lat;
                    userLongitude = position.Lng;
                    Console.WriteLine($"User location: {userLatitude}, {userLongitude}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to get user location: {ex.Message}");
                }
            }

        }
    }
}
