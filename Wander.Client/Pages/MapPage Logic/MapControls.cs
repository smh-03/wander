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
using System.Text.Json.Nodes;
using System.Net.Http.Json;
using SharpKml.Base;
using SharpKml.Dom;
using SharpKml.Engine;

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
        private async void ViewTrail(int id)
        {
            //THIS ONE SHOULD BE A DIFFERENT COLOR AND NOT BE EDITABLE
            _plotTrails = await wayservice.GetPlotTrailsAsync(id);

            var trail = await wayservice.GetTrail(id);

            await UploadWaysPlot(_plotTrails);

            JsonNode jsonNode = JsonNode.Parse(trail.TrailHead);

            // Check if it's a Feature or a direct Geometry
            JsonNode geometryNode = jsonNode["type"]?.ToString() == "Feature"
                ? jsonNode["geometry"]
                : jsonNode;

            // Extract coordinates based on geometry type
            JsonNode coordinatesNode = geometryNode["coordinates"];

            await _module.InvokeVoidAsync("loadMapLocation", (double)coordinatesNode[0], (double)coordinatesNode[1]);
        }

        //******************************************************************
        private async void EditTrail(int id)
        {
            //THIS ONE SHOULD PLACE IT ON THE PLOTTING LAYER IN RED. SAYING THAT TS GOOD TO EDIT
            ViewTrail(id);
        }

        //******************************************************************
        private async void RenameTrail(int id)
        {
            string newName = renameInputs.ContainsKey(id) ? renameInputs[id] : "";

            renamingTrails.Remove(id);
            
            await wayservice.RenameTrail(id, newName);

            var trail = usersTrails.FirstOrDefault(t => t.TrailID == id);
            if (trail != null)
                trail.TrailName = newName;
            StateHasChanged();
        }

        //******************************************************************
        private async void DeleteTrail(int id)
        {
            await wayservice.DeleteTrail(id, currentUser.UserID);

            usersTrails.Remove(usersTrails.FirstOrDefault(t => t.TrailID == id));

            StateHasChanged();
        }

        //******************************************************************
        private async void SaveEditChanges(int id)
        {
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
                            SegmentPath = alltrails[i]
                        };

                        trailsegs.Add(newTrailSegment);
                    }
                }
                
                await trailsegmentservice.EditTrail(id, newTrail, trailsegs);
            }

            editingTrails.Remove(id);
            StateHasChanged();
        }
    

        //******************************************************************
        private async void DiscardEditChanges(int id)
        {
            await _module.InvokeVoidAsync("clearCanvas");

            ViewTrail(id);
        }

        //******************************************************************
        private async void CancelEdit(int id)
        {
            //Remove just these lines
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

            // Check for unique trail name
            var existingTrails = await trailsegmentservice.GetTrailsAsync(currentUser.UserID);
            if (existingTrails.Count() > 50)
            {
                saveTrailButtonText = "Max of 50 saved trails per account";
                StateHasChanged();
                await Task.Delay(2000);
                saveTrailButtonText = "Save Current Plot";
                StateHasChanged();
                return;
            }
            else if (existingTrails.Any(t => t.TrailName.Equals(trailName, StringComparison.OrdinalIgnoreCase)) )
            {
                saveTrailButtonText = "Name Already Exists";
                StateHasChanged();
                await Task.Delay(2000); // Briefly show error
                saveTrailButtonText = "Save Current Plot";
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

        //******************************************************************
        // Adds a new trail to the database
        public async Task DownloadTrail()
        {
            // This will be the location of the Placemark.
            var point = new SharpKml.Dom.Point();
            point.Coordinate = new Vector(-13.163959, -72.545992);

            // This is the Element we are going to save to the Kml file.
            var placemark = new Placemark
            {
                Geometry = point,
                Name = "Machu Picchu",
            };

            // This allows us to save and Element easily.
            KmlFile kml = KmlFile.Create(placemark, false);
            await JSRuntime.InvokeAsync<object>("saveFile", "trail", kml);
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
                //THIS ONE SHOULD BE A DIFFERENT COLOR AND NOT BE EDITABLE

                JsonNode? jsonNode = JsonNode.Parse(trail.TrailHead);

                // Check if it's a Feature or a direct Geometry
                JsonNode geometryNode = jsonNode["type"]?.ToString() == "Feature"
                    ? jsonNode["geometry"]
                    : jsonNode;

                // Extract coordinates based on geometry type
                JsonNode coordinatesNode = geometryNode["coordinates"];

                await _module.InvokeVoidAsync("loadMapLocation", (double)coordinatesNode[1], (double)coordinatesNode[0]);
        }
    }
}