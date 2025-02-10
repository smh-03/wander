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
    //Functions here should directly relate to some html element on the map
    public partial class MapPage
    {
        // Holds reference to the JS module for map-related functions.
        private IJSObjectReference? _module;
        private DotNetObjectReference<MapPage> _objRef;

        // Holds the result of JS function calls.
        private string? _result;

        // Default zoom threshold
        private int _zoomThreshold = 12;

        // Holds the lat/lng values set on the page
        // TODO: remove these when those controls get deprecated.
        private float _latitude = 0;
        private float _longitude = 0;

        // Holds location searches
        private string _searchQuery = "";

        // Toggles dynamic loading. Also toggles dynamic loading button.
        private bool _loadingOnStop = false;
        private string loadingSetting => _loadingOnStop ? "On" : "Off";

        // The assigned value is simply the first row of the database, and is for testing purposes only.
        // TODO: change the value based on selection from map.
        private Way _selectedWay = new Way { _id = 197761806 };

        // Holds the list of 'Way' objects to be displayed on the map.
        private List<Way> _ways = new List<Way>();

        // Holds the list of 'Waypoint' objects to be displayed on the map.
        private List<Waypoint> _points = new List<Waypoint>();

        //******************************************************************
        // Directly calls any JSInterop functions that require no arguments
        private async Task CallJSFunction(string jsFunction)
        {
            await InitMapIfNull();
            await _module.InvokeAsync<string>(jsFunction);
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
            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single way we received
            //foreach (var trail in _ways)
            //{
            //    //Turn each GeoJson string into a feature collection
            //    string str = BuildGeoJsonForWay(trail);

            //    //Add it to the map
            //    await _module.InvokeAsync<string>("addLines", str);
            //}

            List<string> ways = new List<string>();
            foreach (var trail in _ways)
            {
                ways.Add(BuildGeoJsonForWay(trail));
            }
            await _module.InvokeAsync<string>("addLines", ways);
        }

        public async Task UploadWaypoints()
        {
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
        // From the selected way, get all ways that intersect with the selected way.
        // PostGIS definition of intersecting: crossing, held within, touching, and overlapping.
        // Currently only ever calls row 1 of the database.
        public async Task AddAllTrailsCrossing()
        {
            await InitMapIfNull();

            _ways = await wayservice.GetWaysCrossingAsync(_selectedWay._id);

            await UploadWays();
        }

        //*******************************************************************
        // Sets the current zoom threshold for the map.
        // Map should automatically unload any trails when zoomed out.
        private async Task SetZoomThreshold()
        {
            await InitMapIfNull();
            await _module!.InvokeVoidAsync("setZoomThreshold", _zoomThreshold);
        }

        //******************************************************************
        // Jumps/pans to given lat/lng values
        public async Task LoadMapLocation()
        {
            await InitMapIfNull();
            await _module.InvokeVoidAsync("loadMapLocation", _latitude, _longitude);
        }

        //******************************************************************
        // Fetches the list of points, and puts them on the map.
        public async Task GetPoints()
        {
            _points = await waypointservice.GetPointsAsync();

            await UploadWaypoints();
        }

        //******************************************************************
        // Adds a new point to database
        public async Task SubmitPoint()
        {
            // Create a Point using NetTopologySuite
            var geomPoint = new Point(_longitude, _latitude)
            {
                // Indicates that this is referred to by a latitude and longitude coord.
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

        //*******************************************************************
        // Gets the latitude and longitude of a given location, then jumps/pans there.
        private async Task SearchLocation()
        {
            if (string.IsNullOrWhiteSpace(_searchQuery))
                return;

            // Use the geocoding service to get coordinates
            var coordinates = await geocodingservice.GetCoordinates(_searchQuery);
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
    }
}