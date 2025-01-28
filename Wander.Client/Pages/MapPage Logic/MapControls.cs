using Microsoft.JSInterop;
using NetTopologySuite.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using Wander.Client.APIs;
using NetTopologySuite.Geometries;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        // Holds reference to the JS module for map-related functions.
        private IJSObjectReference? module;
        private DotNetObjectReference<MapPage> objRef;

        // Holds the result of JS function calls.
        private string? result;

        //Default zoom threshold
        private int zoomThreshold = 12;

        private float latitude = 0;
        private float longitude = 0;

        private string searchQuery = "";

        private bool loadingOn = true;
        private string loadingSetting => loadingOn ? "On" : "Off";

        // The assigned value is simply the first row of the database, and is for testing purposes only
        private Way selectedWay = new Way { _id = 197761806 };

        // Holds the list of 'Way' objects to be displayed on the map.
        private List<Way> ways = new List<Way>();

        // Holds the list of 'Waypoint' objects to be displayed on the map.
        private List<Waypoint> points = new List<Waypoint>();

        //******************************************************************
        // Initializes the map when the page is first rendered.
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                objRef = DotNetObjectReference.Create(this);

                // Loads the map JS module and calls the 'load_map' function.
                await InitMapIfNull();

                if (module != null)
                {
                    var dotNetHelper = DotNetObjectReference.Create(this);
                    result = await module.InvokeAsync<string>("load_map", dotNetHelper);
                }
                await JSRuntime.InvokeVoidAsync("addMoveEndHandler", objRef);
            }
        }

        async Task InitMapIfNull()
        {
            //if map is null, intialize it
            if (module == null)
            {
                module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./JSInterops.js?v=1.0");
            }
        }

        //******************************************************************
        // Ensures the module is disposed of when no longer needed.
        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            if (module != null)
            {
                await module.DisposeAsync();
            }
        }

        public async Task UploadWays()
        {
            if (!loadingOn)
                return;

            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single way we received
            foreach (var trail in ways)
            {
                //Turn each GeoJson string into a feature collection
                string str = BuildGeoJsonForWay(trail);

                //Add it to the map
                await module.InvokeAsync<string>("addLines", str);
            }
        }

        public async Task UploadWaypoints()
        {
            if (!loadingOn)
                return;

            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single point we received
            foreach (var point in points)
            {
                //Turn each GeoJson string into a feature collection
                string str = BuildGeoJsonForWaypoint(point);

                //Add it to the map
                await module.InvokeAsync<string>("addLines", str);
            }
        }

        //******************************************************************
        // Uploads data from the WayService and adds lines to the map.
        public async Task AddAllTrails()
        {
            // Fetches the list of ways.
            ways = await wayservice.GetWaysAsync();

            await UploadWays();
        }

        //******************************************************************
        public async Task AddAllTrailsBounded()
        {
            await InitMapIfNull();

            var bounds = await module.InvokeAsync<Bounds>("getMapBounds");

            if (bounds != null)
            {        // Fetches the list of ways.
                ways = await wayservice.GetWaysBoundedAsync(bounds.SouthWest.Lng,
                                                            bounds.SouthWest.Lat,
                                                            bounds.NorthEast.Lng,
                                                            bounds.NorthEast.Lat);
            }
            Console.WriteLine("Loading in {0} trails", ways.Count);
            await UploadWays();
        }

        //******************************************************************
        public async Task AddAllTrailsCrossing()
        {
            await InitMapIfNull();

            ways = await wayservice.GetWaysCrossingAsync(selectedWay._id);

            await UploadWays();
        }

        //******************************************************************
        public void Dispose()
        {
            objRef?.Dispose();
        }

        //*******************************************************************
        private async Task SetZoomThreshold()
        {
            await InitMapIfNull();
            await module!.InvokeVoidAsync("setZoomThreshold", zoomThreshold);
        }

        //******************************************************************
        public async Task CustomLoadMap()
        {
            await InitMapIfNull();
            await module.InvokeVoidAsync("custom_load_map", latitude, longitude);
        }

        //******************************************************************
        public async Task getPoints()
        {
            // Fetches the list of points.
            points = await waypointservice.GetPointsAsync();

            await UploadWaypoints();
        }

        //******************************************************************
        public async Task submitPoint()
        {
            // Create a Point using NetTopologySuite
            var geomPoint = new Point(longitude, latitude)
            {
                SRID = 4326
            };

            var geoJsonWriter = new GeoJsonWriter();
            string geoJson = geoJsonWriter.Write(geomPoint);

            // Create a new entity and add it to the DbSet
            var newPoint = new Waypoint
            {
                _point = geoJson
            };

            await waypointservice.PostPointAsync(newPoint);
        }

        //******************************************************************
        private async Task ToggleClickToAddMarker()
        {
            await InitMapIfNull();
            await module.InvokeAsync<string>("toggleClickToAddMarker");
        }

        //******************************************************************
        private async Task TogglePlotting()
        {
            await InitMapIfNull();
            await module.InvokeAsync<string>("TogglePlotState");
        }
        //******************************************************************
        private async Task ClearPlotting()
        {
            await InitMapIfNull();
            await module.InvokeAsync<string>("ClearPlotting");
        }

        //*******************************************************************
        private async Task searchLocation()
        {
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                await SearchAndPanToLocation(searchQuery);
            }
        }

        //*******************************************************************
        private async Task SearchAndPanToLocation(string location)
        {
            // Use the geocoding service to get coordinates
            var coordinates = await geocodingservice.GetCoordinates(location);
            if (coordinates.HasValue)
            {
                var (lat, lon) = coordinates.Value;

                await JSRuntime.InvokeVoidAsync("panToLocation", lat, lon);
            }
            else
            {
                Console.WriteLine("Location not found.");
            }
        }

        //******************************************************************
        void ToggleLoadingTrails()
        {
            loadingOn = !loadingOn;
        }
    }
}
