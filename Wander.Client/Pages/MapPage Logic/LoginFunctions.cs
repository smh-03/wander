using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using Wander.Shared.Models;
using Microsoft.AspNetCore.Components;
using AntDesign;
using Wander.Client.APIs;
using System.ComponentModel.Design;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        private User currentUser = new User();
        [Required]
        string confirmPassword = "";
        private bool loggedIn = false;
        private bool stayLoggedIn = true;
        private bool registering = false;
        Form<User> logInForm;
        Form<User> registerForm;
        private int returnCode = -1;

        //******************************************************************
        // Triggers when login form is submitted
        private async void OnFinishLogIn(EditContext editContext)
        {
            returnCode = await userservice.LogInUser(currentUser);

            if (returnCode == -1)
                logInForm?.SetValidationMessages("Username", ["User not found."]);
            else if (returnCode == -2)
                logInForm?.SetValidationMessages("Password", ["Incorrect Password."]);
            else
            {
                loggedIn = true;
                StateHasChanged();
            }
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private async void OnFinishFailedLogIn(EditContext editContext)
        {
        }

        private async void OnFinishRegister(EditContext editContext)
        {
            if(confirmPassword != currentUser.Password)
            {
                confirmPasswordField?.SetValidationMessage("Password", ["Passwords do not match."]);
                return;
            }

            returnCode = await userservice.RegisterUser(currentUser);

            if (returnCode == -1)
                registerForm?.SetValidationMessages("Username", ["User already exists."]);
            else if (returnCode == -2)
                registerForm?.SetValidationMessages("Password", ["Error creating account."]);
            else
            {
                loggedIn = true;
                StateHasChanged();
            }
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private async void OnFinishFailedRegister(EditContext editContext)
        {
        }
    }
}
