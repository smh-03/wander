using Microsoft.JSInterop;
using NetTopologySuite.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using Wander.Client.APIs;
using NetTopologySuite.Geometries;
using AntDesign;
using Newtonsoft.Json.Linq;

namespace Wander.Client.Pages
{
    // Functions here should only be directly called by either:
    // Blazor, on a page load/unload
    // Or from other MapPage methods
    public partial class MapPage
    {
        //******************************************************************
        // Initializes the map whenever the page is accessed.
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _objRef = DotNetObjectReference.Create(this);

                // Loads the map JS module and calls the 'intialMapLoad' function.
                await InitMapIfNull();

                if (_module != null)
                {
                    var dotNetHelper = DotNetObjectReference.Create(this);
                    _result = await _module.InvokeAsync<string>("initialMapLoad", dotNetHelper);
                    await JSRuntime.InvokeVoidAsync("addMoveEndHandler", _objRef);
                    await AddAllTrailsBounded();

                    Console.WriteLine("Fetching user data...");
                    var storedSession = await localStorage.GetItemAsync<SessionToken>("storedSession");
                    Console.WriteLine(storedSession);
                    if (storedSession != null)
                    {
                        Console.WriteLine("Existing session found, validating...");
                        currentSession = storedSession;
                        if(await ValidateSession())
                        {
                            Console.WriteLine("Session found!");
                            currentUser = await userservice.GrabUserWithToken(currentSession);
                            Console.WriteLine("User ID: " + currentUser.UserID);
                            loggedIn = true;
                            StateHasChanged();
                        }
                    }

                    await GetUserLocation();

                    if (_userLatitude != null)
                        await _module.InvokeVoidAsync("loadMapLocation", _userLatitude, _userLongitude);
                }

                await LoadUserTrails();
            }
        }

        //******************************************************************
        // Initializes the map if it has been invalidated.
        async Task InitMapIfNull()
        {
            // If map is null, intialize it
            if (_module == null)
                _module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./JSInterops/Interop.js?v=1.0");
        }

        //******************************************************************
        // Adds trails to map
        public async Task UploadWays()
        {
            // Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            List<string> ways = new List<string>();
            List<int> trailIds = new List<int>();
            Dictionary<int, string?> names;

            if (_ways == null)
                return;

            // get all ids
            foreach (var trail in _ways)
            {
                trailIds.Add(trail.TrailID);
            }

            // get a dictionary of ids and names
            names = await wayservice.GetTrailNamesAsync(trailIds);

            foreach (var trail in _ways)
            {
                ways.Add(BuildGeoJsonForTrailSegment(trail, names));
            }


            if (_module != null)
                _result = await _module.InvokeAsync<string>("addLines", ways);
        }

        //******************************************************************
        public async Task UploadWaysPlot(List<TrailSegment> segs)
        {
            await InitMapIfNull();

            List<string> ways = new List<string>();
            if (segs == null) return;

            foreach (var trail in segs)
            {
                ways.Add(BuildGeoJsonForTrailSegment(trail, null));
            }

            if(_module != null)
            {
                _result = await _module.InvokeAsync<string>("addPlot", ways);
            }
        }

        //******************************************************************
        // Adds points to map
        public async Task UploadWaypoints()
        {
            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single point we received
            List<string> points = new List<string>();
            if (_points == null)
                return;
            foreach (var trail in _points)
            {
                points.Add(BuildGeoJsonForUserPoint(trail));
            }

            if (_module != null)
                await _module.InvokeAsync<string>("addLines", points);
        }

        //*******************************************************************
        // Constructs a Feature Collection so that each way may be added to the map
        public string BuildGeoJsonForTrailSegment(TrailSegment segment, Dictionary<int, string?>? names)
        {
            if (segment.SegmentPath == null)
                throw new InvalidDataException("Must provide segment path");

            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(segment.SegmentPath).RootElement,
                Properties = new Dictionary<string, object>
                {
                    { "trailid", segment.TrailID },
                    { "segmentid", segment.SegmentID },
                    { "distance", segment.Distance },
                    { "name", names == null ? "none" : names[segment.TrailID] }
                }
            };

            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { feature }
            };

            // Serialize the FeatureCollection to GeoJSON
            var serialized = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false // Optionally set true for pretty-print
            });

            return serialized;
        }

        //*******************************************************************
        // Constructs a Feature Collection so that each UserPoint may be added to the map
        public string BuildGeoJsonForUserPoint(UserPoint point)
        {
            if (string.IsNullOrWhiteSpace(point.Waypoint))
                throw new InvalidDataException("Must provide a valid Waypoint GeoJSON");

            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(point.Waypoint).RootElement,
                Properties = new Dictionary<string, object>
        {
            { "userid", point.UserID },
            { "pointid", point.PointID },
            { "name", point.PointName ?? "" }
        }
            };

            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { feature }
            };

            var serialized = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            return serialized;
        }


        //******************************************************************
        // Disposes of the dotnet helper when the page is unloaded
        public void Dispose()
        {
            _objRef?.Dispose();
        }

        //******************************************************************
        // Ensures the _module is disposed of when no longer needed.
        // Deletes the session token when no longer needed
        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            if (_module != null)
            {
                await _module.DisposeAsync();
            }

            if (!stayLoggedIn)
            {
                await sessionTokenService.DeleteSession(currentSession);
            }
        }

        //******************************************************************
        // Toggles whether or not dynamic loading is enabled.
        void ToggleLoadingTrails()
        {
            _loadingOnStop = !_loadingOnStop;
        }

        //Data Transfer Object to send data to server as one paramter for trail submission
        public class TrailRequest
        {
            public Trail trail { get; set; }
            public List<TrailSegment> way { get; set; }
            public int userid { get; set; }
        }

        //DTO because mapping between usertrails causes infinite loops
        public class TrailDto
        {
            public int TrailID { get; set; }
            public string? TrailName { get; set; }
            public double TrailLength { get; set; }
        }
    }
}