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

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("api/users");
        }

        public async Task<User> GetUserAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<User>($"api/users/{id}");
        }

        public async Task AddUserAsync(User user)
        {
            await _httpClient.PostAsJsonAsync("api/users", user);
        }

        public async Task UpdateUserAsync(int id, User user)
        {
            await _httpClient.PutAsJsonAsync($"api/users/{id}", user);
        }

        public async Task DeleteUserAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/users/{id}");
        }
    }

    public class WayService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        public WayService(HttpClient httpClient)
        {
            this._httpClient = httpClient;

            _options = new JsonSerializerOptions{
                NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
            };
            _options.Converters.Add(new NetTopologySuite.IO.Converters.GeoJsonConverterFactory());
        }

        public async Task<List<Way>> GetWaysAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Way>>("api/ways", _options);
        }

        public async Task<Way> GetWayAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Way>($"api/ways/{id}");
        }

        public async Task AddWayAsync(Way way)
        {
            await _httpClient.PostAsJsonAsync("api/ways", way);
        }

        public async Task UpdateWayAsync(int id, Way way)
        {
            await _httpClient.PutAsJsonAsync($"api/ways/{id}", way);
        }

        public async Task DeleteWayAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/ways/{id}");
        }
    }
}
