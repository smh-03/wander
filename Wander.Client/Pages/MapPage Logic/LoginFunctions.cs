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
        private async void OnFinishLogIn()
        {
            currentUser.UserID = await userservice.LogInUser(currentUser);

            if (currentUser.UserID == -1)
                logInForm?.SetValidationMessages("Username", ["User not found."]);
            else if (currentUser.UserID == -2)
                logInForm?.SetValidationMessages("Password", ["Incorrect Password."]);
            else
            {
                loggedIn = true;
                StateHasChanged();

                if (stayLoggedIn)
                {
                    await localStorage.SetItemAsync("storedUser", currentUser);
                }
            }
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private async void OnFinishFailedLogIn()
        {
        }

        private async void OnFinishRegister()
        {
            if(confirmPassword != currentUser.Password)
            {
                registerForm?.SetValidationMessages("Password", ["Passwords do not match."]);
                return;
            }

            currentUser.UserID = await userservice.RegisterUser(currentUser);

            if (currentUser.UserID == -1)
                registerForm?.SetValidationMessages("Username", ["User already exists."]);
            else if (currentUser.UserID == -2)
                registerForm?.SetValidationMessages("Password", ["Error creating account."]);
            else
            {
                loggedIn = true;
                StateHasChanged();
            }
        }

        //******************************************************************
        // Triggers if register form doesnt submit properly
        // Currently not handled
        private async void OnFinishFailedRegister()
        {
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private async void OnLogOut()
        {
            loggedIn = false;

            await localStorage.SetItemAsync<User>("storedUser", null);
        }
    }
}
