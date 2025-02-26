using Microsoft.JSInterop;
using NetTopologySuite.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using Wander.Client.Classes;
using Wander.Shared.Models;
using Wander.Client.APIs;
using NetTopologySuite.Geometries;
using NetTopologySuite.Features;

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

                    var storedUser = await localStorage.GetItemAsync<User>("storedUser");
                    if (storedUser != null)
                    {
                        currentUser = storedUser;
                        loggedIn = true;
                        StateHasChanged();
                    }
                }
            }
        }

        //******************************************************************
        // Initializes the map if it has been invalidated.
        async Task InitMapIfNull()
        {
            //if map is null, intialize it
            if (_module == null)
            {
                _module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./JSInterops/Interop.js?v=1.0");
            }
        }

        //******************************************************************
        // Adds trails to map
        public async Task UploadWays()
        {
            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            List<string> ways = new List<string>();
            foreach (var trail in _ways)
            {
                ways.Add(BuildGeoJsonForTrailSegment(trail));
            }
            await _module.InvokeAsync<string>("addLines", ways);
        }

        public async Task UploadNames()
        {
            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            List<string> names = new List<string>();
            foreach (var name in _trailnames)
            {
                names.Add(BuildGeoJsonForTrailNames(name));
            }
            await _module.InvokeAsync<string>("addLines", names);
        }

        //******************************************************************
        // Adds points to map
        public async Task UploadWaypoints()
        {
            //Ensure that the map is initialized before we try to add to it.
            await InitMapIfNull();

            //Loop through every single point we received
            List<string> points = new List<string>();
            foreach(var trail in _points)
            {
                points.Add(BuildGeoJsonForUserPoint(trail));
            }
            await _module.InvokeAsync<string>("addLines", points);
        }

        //*******************************************************************
        // Gets the endpoints of a given geojson line.
        public static (double[] start, double[] end) GetLineEndpoints(string geoJson)
        {
            try
            {
                // Parse the GeoJSON
                var geoJsonObject = JsonSerializer.Deserialize<JsonDocument>(geoJson);

                // Ensure the "features" array exists
                if (!geoJsonObject.RootElement.TryGetProperty("features", out var featuresArray) || !featuresArray.EnumerateArray().Any())
                {
                    throw new KeyNotFoundException("The GeoJSON does not contain a 'features' array or it is empty.");
                }

                // Access the first feature
                var firstFeature = featuresArray.EnumerateArray().First();

                // Validate the "geometry" property in the feature
                if (!firstFeature.TryGetProperty("geometry", out var geometry))
                {
                    throw new KeyNotFoundException("The 'geometry' object is missing in the first feature.");
                }

                // Ensure the geometry is a LineString
                if (geometry.GetProperty("type").GetString() != "LineString")
                {
                    throw new InvalidOperationException("The 'geometry.type' must be 'LineString' in the first feature.");
                }

                // Validate the "coordinates" property
                if (!geometry.TryGetProperty("coordinates", out var coordinatesArray))
                {
                    throw new KeyNotFoundException("The 'coordinates' array is missing in the geometry object.");
                }

                // Extract the first and last coordinates
                var coordinates = coordinatesArray.EnumerateArray();
                var start = coordinates.First().EnumerateArray().Select(c => c.GetDouble()).ToArray();
                var end = coordinates.Last().EnumerateArray().Select(c => c.GetDouble()).ToArray();

                return (start, end);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to extract endpoints from GeoJSON: {ex.Message}", ex);
            }
        }

        //*******************************************************************
        // Constructs a Feature Collection so that each way may be added to the map
        public string BuildGeoJsonForTrailSegment(TrailSegment segment)
        {            
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(segment.SegmentPath).RootElement,
                Properties = new Dictionary<string, object>
        {
            { "trailid", segment.TrailID },
            { "segmentid", segment.SegmentID },
            { "terrain", segment.Terrain ?? "" },
            { "distance", segment.Distance }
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

        public string BuildGeoJsonForTrailNames(Trail trail)
        {
            var nFeature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(trail.TrailName).RootElement,
                Properties = new Dictionary<string, object>
        {
                { "trailname", trail.TrailName },
                { "trailid", trail.TrailID },
                { "length", trail.TrailLength }
        }
            };


            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { nFeature }
            };

            // Serialize the FeatureCollection to GeoJSON
            var serialized = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false // Optionally set true for pretty-print
            });

            return serialized;

        }

        //*******************************************************************
        // Constructs a Feature Collection so that each point may be added to the map
        public string BuildGeoJsonForUserPoint(UserPoint point)
        {
            var feature = new GeoJsonFeature
            {
                Geometry = JsonDocument.Parse(point.Waypoint).RootElement,
                Properties = new Dictionary<string, object>
                {
                    { "pointid", point.PointID },
                    { "waypoint", point.Waypoint },
                    { "pointname", point.PointName }
                }
            };

            var featureCollection = new GeoJsonFeatureCollection
            {
                Features = new List<GeoJsonFeature> { feature }
            };

            // Serialize the FeatureCollection to GeoJSON
            var a = JsonSerializer.Serialize(featureCollection, new JsonSerializerOptions
            {
                WriteIndented = false // Optionally set true for pretty-print
            });

            return a;
        }

        //******************************************************************
        // Disposes of the dotnet helper when the page is unloaded
        public void Dispose()
        {
            _objRef?.Dispose();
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

        //******************************************************************
        // Toggles whether or not dynamic loading is enabled.
        void ToggleLoadingTrails()
        {
            _loadingOnStop = !_loadingOnStop;
        }
    }
}