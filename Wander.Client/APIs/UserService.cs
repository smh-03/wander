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
            _httpClient = httpClient;
        }

        //*******************************************************************
        // Fetches a list of users from the API.
        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("api/users");
        }

        //*******************************************************************
        // Fetches a specific user by ID from the API.
        public async Task<User> GetUserAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/users/{id}");
        }

        //*******************************************************************
        // Sends a POST request to add a new user to the API.
        public async Task AddUserAsync(User user)
        {
            await _httpClient.PostAsJsonAsync("api/users", user);
        }

        //*******************************************************************
        // Sends a PUT request to update an existing user by ID.
        public async Task UpdateUserAsync(int id, User user)
        {
            await _httpClient.PutAsJsonAsync($"api/users/{id}", user);
        }

        //*******************************************************************
        // Sends a DELETE request to remove a user by ID.
        public async Task DeleteUserAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/users/{id}");
        }
    }
}