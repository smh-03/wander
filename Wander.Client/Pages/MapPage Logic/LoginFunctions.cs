using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using Wander.Shared.Models;
using Microsoft.AspNetCore.Components;
using AntDesign;
using Wander.Client.APIs;
using System.ComponentModel.Design;
using NetTopologySuite.Noding;

namespace Wander.Client.Pages
{
    public partial class MapPage
    {
        private SessionToken currentSession = new SessionToken();
        private User currentUser = new User();
        [Required] string confirmPassword = "";
        bool loggedIn = false;
        // Below parameter always calls StateHasChanged when loggedIn is changed
        [Parameter]
        public bool LoggedIn
        {
            get => loggedIn;
            set
            {
                loggedIn = value;
                StateHasChanged();
            }
        }


        private bool stayLoggedIn = true;
        private bool registering = false;

        Form<User>? logInForm;
        Form<User>? registerForm;
        private string? passwordStrengthMessage;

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
                StartNewSession();
            }
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private void OnFinishFailedLogIn()
        {
        }

        //******************************************************************
        // Triggers when the register form is completed
        private async void OnFinishRegister()
        {
            if(confirmPassword != currentUser.Password)
            {
                registerForm?.SetValidationMessages("Password", ["Passwords do not match."]);
                return;
            }

            int strength = CheckPasswordStrength(currentUser.Password);
            if (strength != 11111)
            {
                registerForm?.SetValidationMessages("Password", ["Password is too weak."]);
                return;
            }

            currentUser.UserID = await userservice.RegisterUser(currentUser);

            if (currentUser.UserID == -1)
                registerForm?.SetValidationMessages("Username", ["User already exists."]);
            else if (currentUser.UserID == -2)
                registerForm?.SetValidationMessages("Password", ["Error creating account."]);
            else
            {
                StartNewSession();
            }
        }

        //******************************************************************
        // Triggers if register form doesnt submit properly
        // Currently not handled
        private void OnFinishFailedRegister()
        {
        }

        //******************************************************************
        // Checks if the password set is too weak
        private int CheckPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;

            int score = 0;

            if (password.Length >= 8) score = score += 10000;
            if (password.Any(char.IsUpper)) score += 1000;
            if (password.Any(char.IsLower)) score += 100;
            if (password.Any(char.IsDigit)) score += 10;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score += 1;

            if (score != 11111) MissingMessage(score);
            else passwordStrengthMessage = "";

            return score;
        }

        //******************************************************************
        //Updates password strength
        private void UpdatePasswordStrength(ChangeEventArgs e)
        {
            currentUser.Password = e.Value.ToString();
            CheckPasswordStrength(currentUser.Password);
        }

        //******************************************************************
        // Messages for what the password needs
        // Each digit cooresponds to a different message
        private void MissingMessage(int score)
        {
            passwordStrengthMessage = "Missing:\n";

            if ((score / 10000) % 10 == 0)
                passwordStrengthMessage += "- At least 8 characters\n";
            if ((score / 1000) % 10 == 0)
                passwordStrengthMessage += "- An uppercase letter\n";
            if ((score / 100) % 10 == 0)
                passwordStrengthMessage += "- A lowercase letter\n";
            if ((score / 10) % 10 == 0)
                passwordStrengthMessage += "- A digit\n";
            if ((score % 10) == 0)
                passwordStrengthMessage += "- A special character\n";
        }

        //******************************************************************
        // Creates a new session
        // Triggers after register or login, not startup
        private async void StartNewSession()
        {
            currentSession.Token = await sessionTokenService.CreateSession(currentUser.UserID);
            currentUser.Password = "";
            loggedIn = true;

            if (stayLoggedIn)
                await localStorage.SetItemAsync("currentSession", currentSession);
        }

        //******************************************************************
        // Session log out
        private async void LogOut()
        {
            await localStorage.SetItemAsync<SessionToken>("storedSession", null!);
            currentSession.UserID = -1;
            currentSession.Token = "";
            currentUser.UserID = -1;
            currentUser.Username = "";

            loggedIn = false;
        }

        //******************************************************************
        // Validates that the SessionToken is valid
        // Call before writing
        private async Task<bool> ValidateSession()
        {
            bool valid = await sessionTokenService.ValidateSession(currentSession);

            if (!valid)
                LogOut();

            return valid;
        }
    }
}