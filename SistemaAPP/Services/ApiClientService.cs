using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.Maui.Storage;

namespace SistemaAPP.Services
{
    public interface IApiClientService
    {
        Task<T?> GetAsync<T>(string endpoint);
        Task<T?> PostAsync<T>(string endpoint, object data);
    }

    public class ApiClientService : IApiClientService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiClientService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task<HttpClient> CreateAuthenticatedClientAsync()
        {
            var client = _httpClientFactory.CreateClient("API");
            var token = await SecureStorage.Default.GetAsync("auth_token");
            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var client = await CreateAuthenticatedClientAsync();
            return await client.GetFromJsonAsync<T>(endpoint);
        }

        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            var client = await CreateAuthenticatedClientAsync();
            var response = await client.PostAsJsonAsync(endpoint, data);
            if (!response.IsSuccessStatusCode) return default;
            return await response.Content.ReadFromJsonAsync<T>();
        }
    }
}
