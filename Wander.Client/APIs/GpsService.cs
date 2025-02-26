using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

public class GpsService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _jsModule;
    private DotNetObjectReference<GpsService>? _dotNetRef;

    public event Action<double, double>? OnLocationUpdated;


    public GpsService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }


    public async Task InitializeAsync()
    {
        _jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./JSInterops/MapSearchAndMovement.js");
        _dotNetRef = DotNetObjectReference.Create(this);
    }

    public async Task StartTrackingAsync()
    {
        if (_jsModule != null)
            await _jsModule.InvokeVoidAsync("gpsTracker.startTracking", _dotNetRef);
    }

    public async Task StopTrackingAsync()
    {
        if (_jsModule != null)
            await _jsModule.InvokeVoidAsync("gpsTracker.stopTracking");
    }

    [JSInvokable]
    public void UpdateLocation(double latitude, double longitude)
    {
        OnLocationUpdated?.Invoke(latitude, longitude);
    }

    public async ValueTask DisposeAsync()
    {
        if (_jsModule != null)
            await _jsModule.DisposeAsync();
    }
}
