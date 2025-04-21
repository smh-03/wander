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
        private User currentUser = new User();
        [Required] string confirmPassword = "";
        private bool loggedIn = false;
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
                loggedIn = true;
                StateHasChanged();

                if (stayLoggedIn)
                    await localStorage.SetItemAsync("storedUser", currentUser);
            }
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private void OnFinishFailedLogIn()
        {
        }

        private async void OnFinishRegister()
        {
            if(confirmPassword != currentUser.Password)
            {
                registerForm?.SetValidationMessages("Password", ["Passwords do not match."]);
                return;
            }

            string strength = CheckPasswordStrength(currentUser.Password);
            if (strength == "Weak")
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
                loggedIn = true;
                StateHasChanged();
            }
        }

        //******************************************************************
        // Triggers if register form doesnt submit properly
        // Currently not handled
        private void OnFinishFailedRegister()
        {
        }

        //******************************************************************
        // Triggers if login form doesnt submit properly
        // Currently not handled
        private async void OnLogOut()
        {
            loggedIn = false;

            await localStorage.SetItemAsync<User>("storedUser", null!);
        }

        //******************************************************************
        // Checks if the password set is too weak
        private string CheckPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "Weak";

            List<string> issues = new List<string>();

            if (password.Length < 8)
                issues.Add("-At least 8 characters\n");
            if (!password.Any(char.IsUpper))
                issues.Add("-An uppercase letter\n");
            if (!password.Any(char.IsLower))
                issues.Add("-A lowercase letter\n");
            if (!password.Any(char.IsDigit))
                issues.Add("-A digit\n");
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                issues.Add("-A special character\n");

            if (issues.Count == 0)
                return "Strong";

            return "Missing: \n" + string.Join(", ", issues);
        }

        //******************************************************************
        //Updates password strength
        private void UpdatePasswordStrength(ChangeEventArgs e)
        {
            currentUser.Password = e.Value.ToString();
            passwordStrengthMessage = CheckPasswordStrength(currentUser.Password);
        }
    }
}