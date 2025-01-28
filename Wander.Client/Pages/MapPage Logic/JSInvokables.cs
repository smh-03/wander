using Microsoft.JSInterop;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        //******************************************************************
        //Recieve the coordinates from the click event in the map
        [JSInvokable]
        public void ReceiveCoordinates(float lat, float lng)
        {
            latitude = lat;
            longitude = lng;

            StateHasChanged();
        }
    }
}
