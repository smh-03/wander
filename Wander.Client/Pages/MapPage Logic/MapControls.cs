using Microsoft.JSInterop;
using NetTopologySuite.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using Wander.Client.APIs;
using NetTopologySuite.Geometries;
using Microsoft.AspNetCore.Components.Web;
using System.Windows.Input;
using Wander.Client.Layout;
using System.Xml.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace Wander.Client.Pages
{
    // Functions here should directly relate to some html element on the map
    public partial class MapPage
    {
        // Holds reference to the JS module for map-related functions.
        private IJSObjectReference? _module;
        private DotNetObjectReference<MapPage>? _objRef;

        // Holds the result of JS function calls.
        private string? _result;

        // Default zoom threshold
        private double _zoomThreshold = 12;

        // Holds the lat/lng values set on the page
        // TODO: remove these when those controls get deprecated.
        private double _latitude = 0;
        private double _longitude = 0;

        // Toggles dynamic loading. Also toggles dynamic loading button.
        private bool _loadingOnStop = true;
        private string _loadingSetting => _loadingOnStop ? "On" : "Off";

        private string pointName = "";
        private string trailName = "Custom Trail";

        private string saveTrailButtonText = "Save Current Plot";
        private string savePointButtonText = "Submit Point";

        // Holds the list of 'Way' objects to be displayed on the map.
        private List<TrailSegment>? _ways = new List<TrailSegment>();

        // Holds the list of 'Waypoint' objects to be displayed on the map.
        private List<UserPoint>? _points = new List<UserPoint>();

        private List<TrailDto> usersTrails = new List<TrailDto>();
		private bool showTrails = false;

        // For the list of custom trails
        private List<TrailSegment> _plotTrails = new List<TrailSegment>();

        //******************************************************************
        private async void LoadSelectedPlot(int id)
        {
            _plotTrails = await wayservice.GetPlotTrailsAsync(id);
            await UploadWaysPlot(_plotTrails);
        }

        //******************************************************************
        // Directly calls any JSInterop functions that require no arguments
        private async Task CallJSFunction(string jsFunction)
        {
            await InitMapIfNull();
            if (_module != null)
                await _module.InvokeAsync<string>(jsFunction);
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
            //THIS IS A PLACEHOLDER VALUE
            _ways = await wayservice.GetWaysCrossingAsync(000000);

            await UploadWays();
        }

        //*******************************************************************
        // Sets the current zoom threshold for the map.
        // Map should automatically unload any trails when zoomed out.
        private async Task SetZoomThreshold()
        {
            await InitMapIfNull();
            await _module!.InvokeVoidAsync("setZoomThreshold", Convert.ToInt32(_zoomThreshold));
        }

        //******************************************************************
        // Jumps/pans to given lat/lng values
        public async Task LoadMapLocation()
        {
            await InitMapIfNull();
            if (_module != null)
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
        // Adds a new trail to the database
        public async Task SubmitTrail()
        {
            if (!(await userservice.VerifyUser(currentUser)))
            {
                loggedIn = false;
                StateHasChanged();
                return;
            }

            saveTrailButtonText = "Saving...";
            StateHasChanged();

            List<string> alltrails = await _module.InvokeAsync<List<string>>("GetPlotTrails");
            string head = "";

            List<TrailSegment> trailsegs = new List<TrailSegment>();

            if (!string.IsNullOrEmpty(alltrails[0]))
            {
                JObject geoJson = JObject.Parse(alltrails[0]);

                // Check if it's a LineString
                if (geoJson["type"]?.ToString() == "Feature")
                {
                    // If it's a Feature, get the geometry
                    geoJson = (JObject)geoJson["geometry"];
                }

                // Get the coordinates array
                JArray coordinates = (JArray)geoJson["coordinates"];

                // The first element is the starting point
                JArray startPoint = (JArray)coordinates[0];

                // Convert to double array - typically [longitude, latitude]
                double[] coords = startPoint.Select(p => (double)p).ToArray();

                head = $"{{ \"type\": \"Point\", \"coordinates\": [{coords[1]}, {coords[0]}] }}";

                var newTrail = new Trail
                {
                    TrailName = trailName,
                    TrailHead = head
                };

                for (int i = 0; i < alltrails.Count; i++)
                {
                    if (!string.IsNullOrEmpty(alltrails[i]))
                    {
                        var newTrailSegment = new TrailSegment
                        {
                            Terrain = "",
                            SegmentPath = alltrails[i]
                        };

                        trailsegs.Add(newTrailSegment);
                    }
                }

                if (await userservice.VerifyUser(currentUser))
                {
                    await trailsegmentservice.AddWayAsync(newTrail, trailsegs, currentUser.UserID);
                }
            }

            saveTrailButtonText = "Save Current Plot";
        }

        private async Task LocateEnterKeyEvent(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await LoadMapLocation();
            }
        }
		private async Task LoadUserTrails()
		{
			showTrails = !showTrails;
			if (showTrails && usersTrails.Count == 0)
			{
				usersTrails = await trailsegmentservice.GetTrailsAsync(currentUser.UserID);
			}
		}

        private string? _search_name;
        private double? _search_min_len;
        private double? _search_max_len;
        private double _search_distance;
        private double? _search_elevation;

        private List<Trail> results = new()
        {
            new Trail {
                TrailName = "Sunset Ridge",
                TrailLength = 4.2,
            },
            new Trail {
                TrailName = "Mountain Loop",
                TrailLength = 9.1,
            },
            new Trail {
                TrailName = "Riverwalk Trail",
                TrailLength = 2.5,
            }
        };

        private async Task SearchAsync()
        {
            try
            {
                Console.WriteLine("Calling search {0} {1} {2}", _search_name, _search_min_len, _search_max_len);
                results = await wayservice.SearchTrailsAsync(
                    _search_name,
                    _search_min_len,
                    _search_max_len);
                Console.WriteLine("Search returned {0} results", results.Count);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Searching {0}", e.Message);
            }

        }


        private async Task ZoomToTrail(Trail trail)
        {
            Console.WriteLine("go to {0}", trail.TrailName);
            // invoke js function
        }
    }
}