using Microsoft.AspNetCore.Components.Forms;
using Wander.Shared.Models;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        private User currentUser = new User();
        private bool loggedIn = false;

        //******************************************************************
        // Triggers when login form is submitted
        private void OnFinish(EditContext editContext)
        {
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private void OnFinishFailed(EditContext editContext)
        {
        }
    }
}
