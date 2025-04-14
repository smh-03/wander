using Microsoft.JSInterop;
using Wander.Client.Classes;
using Wander.Shared.Models;

#nullable disable

namespace Wander.Client.Pages
{
    // Functions here should be called from within the JSInterops file
    // Effectively handles any map events
    public partial class MapPage
    {
        //******************************************************************
        //Recieve the coordinates from the click event in the map
        [JSInvokable]
        public void ReceiveCoordinates(float lat, float lng)
        {
            _latitude = lat;
            _longitude = lng;

            StateHasChanged();
        }

        //******************************************************************
        // Loads trails within view when the map stops moving
        [JSInvokable]
        public async Task AddAllTrailsBounded()
        {
            if (_loadingOnStop)
            {
                await InitMapIfNull();

                var bounds = await _module.InvokeAsync<Bounds>("getMapBounds");

                if (bounds != null)
                {        // Fetches the list of ways.
                    _ways = await wayservice.GetWaysBoundedAsync(bounds);
                }
                Console.WriteLine("Loading in {0} trails", _ways.Count);
                await UploadWays();
            }
        }

        //******************************************************************
        // Loads trails at your starting location. This function relies on 
        // having access to the starting position. 
        [JSInvokable]
        public async Task AddInitialTrails()
        {
            await InitMapIfNull();

            var bounds = await _module.InvokeAsync<Bounds>("getMapBounds");

            if (bounds != null)
            {
                _ways = await wayservice.GetWaysBoundedAsync(bounds);
            }

            await UploadWays();
        }
    }
}