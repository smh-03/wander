using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Collections;


namespace Wander.Client.Classes
{
    public class UserService
    {
        private readonly HttpClient _httpClient;

        // Constructor that injects HttpClient for API communication.
        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Fetches a list of users from the API.
        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("api/users");
        }

        // Fetches a specific user by ID from the API.
        public async Task<User> GetUserAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/users/{id}");
        }

        // Sends a POST request to add a new user to the API.
        public async Task AddUserAsync(User user)
        {
            await _httpClient.PostAsJsonAsync("api/users", user);
        }

        // Sends a PUT request to update an existing user by ID.
        public async Task UpdateUserAsync(int id, User user)
        {
            await _httpClient.PutAsJsonAsync($"api/users/{id}", user);
        }

        // Sends a DELETE request to remove a user by ID.
        public async Task DeleteUserAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/users/{id}");
        }
    }

    public class WayService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        // Constructor that injects HttpClient and configures JSON serializer options.
        public WayService(HttpClient httpClient)
        {
            this._httpClient = httpClient;

            _options = new JsonSerializerOptions{
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
            };
            _options.Converters.Add(new NetTopologySuite.IO.Converters.GeoJsonConverterFactory());
        }

        // Fetches a list of ways from the API.
        public async Task<List<Way>> GetWaysAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Way>>("api/ways", _options);
        }

        // Fetches a specific way by ID from the API.
        public async Task<Way> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Way>($"api/ways/{id}");
        }

        // Sends a POST request to add a new way to the API.
        public async Task AddWayAsync(Way way)
        {
            await _httpClient.PostAsJsonAsync("api/ways", way);
        }

        // Sends a PUT request to update an existing way by ID.
        public async Task UpdateWayAsync(int id, Way way)
        {
            await _httpClient.PutAsJsonAsync($"api/ways/{id}", way);
        }

        // Sends a DELETE request to remove a way by ID.
        public async Task DeleteWayAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/ways/{id}");
        }
    }
}
