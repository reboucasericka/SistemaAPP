using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Net.Http.Headers;
using Microsoft.Maui.Storage;

namespace SistemaAPP.Services
{
    public class AuthService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            var client = _httpClientFactory.CreateClient("API");
            var loginData = new { Email = email, Password = password };

            var response = await client.PostAsJsonAsync("auth/login", loginData);
            if (!response.IsSuccessStatusCode) return false;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            // Suporta payloads diferentes e evita KeyNotFoundException
            string? token = null;
            string? role = null;
            int professionalId = 0;

            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("token", out var tokenEl) && tokenEl.ValueKind == JsonValueKind.String)
                    token = tokenEl.GetString();

                if (root.TryGetProperty("role", out var roleEl) && roleEl.ValueKind == JsonValueKind.String)
                    role = roleEl.GetString();

                if (root.TryGetProperty("professionalId", out var profEl) &&
                    (profEl.ValueKind == JsonValueKind.Number || profEl.ValueKind == JsonValueKind.String))
                {
                    if (profEl.ValueKind == JsonValueKind.Number && profEl.TryGetInt32(out var p)) professionalId = p;
                    else if (int.TryParse(profEl.GetString(), out var p2)) professionalId = p2;
                }

                // Caso a API envolva os dados em "data"
                if (token == null && root.TryGetProperty("data", out var dataEl) && dataEl.ValueKind == JsonValueKind.Object)
                {
                    if (dataEl.TryGetProperty("token", out var dt) && dt.ValueKind == JsonValueKind.String) token = dt.GetString();
                    if (dataEl.TryGetProperty("role", out var dr) && dr.ValueKind == JsonValueKind.String) role = dr.GetString();
                    if (dataEl.TryGetProperty("professionalId", out var dpi))
                    {
                        if (dpi.ValueKind == JsonValueKind.Number && dpi.TryGetInt32(out var p3)) professionalId = p3;
                        else if (dpi.ValueKind == JsonValueKind.String && int.TryParse(dpi.GetString(), out var p4)) professionalId = p4;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(token))
                await SecureStorage.Default.SetAsync("auth_token", token);

            if (!string.IsNullOrWhiteSpace(role))
                await SecureStorage.Default.SetAsync("role", role);

            if (professionalId > 0)
                await SecureStorage.Default.SetAsync("professional_id", professionalId.ToString());

            await SecureStorage.Default.SetAsync("user_email", email);

            // opcional: se a API retornar name/userName, persistir também
            if (root.TryGetProperty("name", out var nameEl) && nameEl.ValueKind == JsonValueKind.String)
                await SecureStorage.Default.SetAsync("user_name", nameEl.GetString()!);
            else if (root.TryGetProperty("userName", out var unameEl) && unameEl.ValueKind == JsonValueKind.String)
                await SecureStorage.Default.SetAsync("user_name", unameEl.GetString()!);

            return true;
        }

        public Task LogoutAsync()
        {
            SecureStorage.Default.Remove("token");
            SecureStorage.Default.Remove("role");
            SecureStorage.Default.Remove("professional_id");
            SecureStorage.Default.Remove("user_email");
            return Task.CompletedTask;
        }

        public async Task<string?> GetTokenAsync()
        {
            return await SecureStorage.Default.GetAsync("token");
        }
    }
}
