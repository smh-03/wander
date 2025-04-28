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

                    var storedUser = await localStorage.GetItemAsync<User>("storedUser");
                    if (storedUser != null)
                    {
                        currentUser = storedUser;
                        loggedIn = true;
                        StateHasChanged();
                    }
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
        // Add trails to the map
        public async Task UploadWaysPlot(List<TrailSegment> segs)
        {
            await InitMapIfNull();

            List<List<List<double>>> ways = new List<List<List<double>>>();
            if (segs == null) return;

            foreach (var seg in segs)
            {
                if(seg.PathArray != null)
                {
                    ways.Append(seg.PathArray);
                }
            }

            if(_module != null)
            {
                _result = await _module.InvokeAsync<string>("addPlot", ways);
            }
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