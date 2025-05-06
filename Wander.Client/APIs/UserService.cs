using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Wander.Shared.Models;
using System.Collections;

namespace Wander.Client.APIs
{
    public class UserService
    {
        private readonly HttpClient _httpClient;

        //*******************************************************************
        // Constructor that injects HttpClient for API communication.
        public UserService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //*******************************************************************
        // Attempts to login the user
        // Returns -1 if no user is found
        // Returns -2 if password is incorrect
        public async Task<int> LogInUser(User user)
        {
            return await _httpClient.GetFromJsonAsync<int>("api/user/logInUser?name=" + user.Username + "&password=" + user.Password);
        }

        //*******************************************************************
        // Registers a new user
        // Returns -1 if username is already taken
        public async Task<int> RegisterUser(User user)
        {
            return await _httpClient.GetFromJsonAsync<int>("api/user/userSignUp?name=" + user.Username + "&password=" + user.Password);
        }

        public async Task<User> GrabUserWithToken(SessionToken sessionToken)
        {
            return await _httpClient.GetFromJsonAsync<User>("api/user/grabUserWithToken?user=" + sessionToken.UserID + "&token=" + sessionToken.Token);
        }

        public async Task<int> ArbitraryTask(string name)
        {
            return await _httpClient.GetFromJsonAsync<int>("api/user/arbitraryTask?name=" + name);
        }
    }

    public class SessionTokenService
    {
        private readonly HttpClient _httpClient;

        //*******************************************************************
        // Constructor that injects HttpClient for API communication.
        public SessionTokenService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        //*******************************************************************
        // Creates a session
        // Returns -1 on failure
        public async Task<string> CreateSession(int user)
        {
            return await _httpClient.GetFromJsonAsync<string>("api/sessiontoken/createSession?user=" + user);
        }

        //*******************************************************************
        // Validates a session token
        // Returns false if not found
        public async Task<bool> ValidateSession(SessionToken sessionToken)
        {
            Console.WriteLine("Service");
            return await _httpClient.GetFromJsonAsync<bool>("api/sessiontoken/validateSession?user=" + sessionToken.UserID + "&token=" + sessionToken.Token);
        }

        //*******************************************************************
        // Deletes a session token
        // Returns -1 if not found
        public async Task<int> DeleteSession(SessionToken sessionToken)
        {
            return await _httpClient.GetFromJsonAsync<int>("api/sessiontoken/deleteSession?token=" + sessionToken.Token);
        }
    }
}