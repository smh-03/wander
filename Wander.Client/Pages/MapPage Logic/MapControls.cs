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
        private IJSObjectReference? _module;
        private DotNetObjectReference<MapPage> _objRef;

        // Holds the result of JS function calls.
        private string? _result;

        //Default zoom threshold
        private int _zoomThreshold = 12;

        private float _latitude = 0;
        private float _longitude = 0;

        private string _searchQuery = "";

        private bool _loadingOn = true;
        private string loadingSetting => _loadingOn ? "On" : "Off";

        // The assigned value is simply the first row of the database, and is for testing purposes only
        private Way _selectedWay = new Way { _id = 197761806 };

        // Holds the list of 'Way' objects to be displayed on the map.
        private List<Way> _ways = new List<Way>();

        // Holds the list of 'Waypoint' objects to be displayed on the map.
        private List<Waypoint> _points = new List<Waypoint>();

        //******************************************************************
        // Initializes the map when the page is first rendered.
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _objRef = DotNetObjectReference.Create(this);

                // Loads the map JS _module and calls the 'load_map' function.
                await InitMapIfNull();

                if (_module != null)
                {
                    var dotNetHelper = DotNetObjectReference.Create(this);
                    _result = await _module.InvokeAsync<string>("load_map", dotNetHelper);
                }
                await JSRuntime.InvokeVoidAsync("addMoveEndHandler", _objRef);
            }
        }

        async Task InitMapIfNull()
        {
            //if map is null, intialize it
            if (_module == null)
            {
                _module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./JSInterops.js?v=1.0");
            }
        }

        //******************************************************************
        // Ensures the _module is disposed of when no longer needed.
        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            if (_module != null)
            {
                await _module.DisposeAsync();
            }
        }

        public async Task UploadWays()
        {
            if (!_loadingOn)
                return;

            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single way we received
            foreach (var trail in _ways)
            {
                //Turn each GeoJson string into a feature collection
                string str = BuildGeoJsonForWay(trail);

                //Add it to the map
                await _module.InvokeAsync<string>("addLines", str);
            }
        }

        public async Task UploadWaypoints()
        {
            if (!_loadingOn)
                return;

            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single point we received
            foreach (var point in _points)
            {
                //Turn each GeoJson string into a feature collection
                string str = BuildGeoJsonForWaypoint(point);

                //Add it to the map
                await _module.InvokeAsync<string>("addLines", str);
            }
        }

        //******************************************************************
        // Uploads data from the WayService and adds lines to the map.
        public async Task AddAllTrails()
        {
            // Fetches the list of ways.
            _ways = await wayservice.GetWaysAsync();

            await UploadWays();
        }

        //******************************************************************
        public async Task AddAllTrailsBounded()
        {
            await InitMapIfNull();

            var bounds = await _module.InvokeAsync<Bounds>("getMapBounds");

            if (bounds != null)
            {        // Fetches the list of ways.
                _ways = await wayservice.GetWaysBoundedAsync(bounds.SouthWest.Lng,
                                                            bounds.SouthWest.Lat,
                                                            bounds.NorthEast.Lng,
                                                            bounds.NorthEast.Lat);
            }
            Console.WriteLine("Loading in {0} trails", _ways.Count);
            await UploadWays();
        }

        //******************************************************************
        public async Task AddAllTrailsCrossing()
        {
            await InitMapIfNull();

            _ways = await wayservice.GetWaysCrossingAsync(_selectedWay._id);

            await UploadWays();
        }

        //******************************************************************
        public void Dispose()
        {
            _objRef?.Dispose();
        }

        //*******************************************************************
        private async Task SetZoomThreshold()
        {
            await InitMapIfNull();
            await _module!.InvokeVoidAsync("setZoomThreshold", _zoomThreshold);
        }

        //******************************************************************
        public async Task CustomLoadMap()
        {
            await InitMapIfNull();
            await _module.InvokeVoidAsync("custom_load_map", _latitude, _longitude);
        }

        //******************************************************************
        public async Task getPoints()
        {
            // Fetches the list of points.
            _points = await waypointservice.GetPointsAsync();

            await UploadWaypoints();
        }

        //******************************************************************
        public async Task submitPoint()
        {
            // Create a Point using NetTopologySuite
            var geomPoint = new Point(_longitude, _latitude)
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
            await _module.InvokeAsync<string>("toggleClickToAddMarker");
        }

        //******************************************************************
        private async Task TogglePlotting()
        {
            await InitMapIfNull();
            await _module.InvokeAsync<string>("TogglePlotState");
        }
        //******************************************************************
        private async Task ClearPlotting()
        {
            await InitMapIfNull();
            await _module.InvokeAsync<string>("ClearPlotting");
        }

        //*******************************************************************
        private async Task searchLocation()
        {
            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                await SearchAndPanToLocation(_searchQuery);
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
            _loadingOn = !_loadingOn;
        }
    }
}
