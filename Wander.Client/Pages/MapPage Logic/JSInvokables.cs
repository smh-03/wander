using Microsoft.JSInterop;
using NetTopologySuite.IO;
using Wander.Client.Classes;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;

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

        [JSInvokable]
        //******************************************************************
        // Adds a new point to database
        public async Task SubmitPoint(double lat, double lng, string name)
        {
            if (!(await userservice.VerifyUser(currentUser)))
            {
                loggedIn = false;
                StateHasChanged();
                return;
            }            
            
            // Create a Point using NetTopologySuite
            var geomPoint = new Point(lng, lat)
            {
                // Indicates that this is referred to by a latitude and longitude coord.
                SRID = 4326
            };

            var geoJsonWriter = new GeoJsonWriter();
            string geoJson = geoJsonWriter.Write(geomPoint);

            // Create a new entity and add it to the DbSet
            var newPoint = new UserPoint
            {
                UserID = currentUser.UserID, 
                PointName = name,
                Waypoint = geoJson
            };

            if (await userservice.VerifyUser(currentUser))
            {
                await waypointservice.PostPointAsync(newPoint);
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

        //toggles between miles and km
        [JSInvokable]
        private async Task ToggleMilesKM()
        {
            if (_ways == null)
                return;

            _displayInMiles = !_displayInMiles;

            foreach (var segment in _ways)
            {
                if (segment != null)
                {
                    if (_displayInMiles)
                    {
                        segment.Distance = segment.Distance * 0.621371;
                    }
                    else
                    {
                        segment.Distance = segment.Distance / 0.621371;
                    }
                }
            }

        

            // If trails are already on the map, re-upload them to refresh
            await UploadWays();

            StateHasChanged();

            await JS.InvokeVoidAsync("setDisplayUnit", _displayInMiles);

        }
    }
}