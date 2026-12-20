using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TaskFlow.Blazor.Models.Auth;
using TaskFlow.Blazor.Models.Tags;
using TaskFlow.Blazor.Models.Tasks;

namespace TaskFlow.Blazor.Services;

public sealed class ApiClient(IHttpClientFactory factory, AuthSession session)
{
    private HttpClient Client(bool auth = false)
    {
        var client = factory.CreateClient("TaskFlowApi");
        if (auth && !string.IsNullOrWhiteSpace(session.AccessToken))
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }

    public async Task<(bool Success, string Message)> LoginAsync(LoginRequest request)
    {
        using var response = await Client().PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode) return (false, await Error(response));
        var tokens = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (tokens is null || string.IsNullOrWhiteSpace(tokens.AccessToken) ||
            string.IsNullOrWhiteSpace(tokens.RefreshToken))
            return (false, "The API returned an invalid login response.");
        session.SetTokens(tokens.AccessToken, tokens.RefreshToken);
        return (true, "Signed in.");
    }

    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        using var response = await Client().PostAsJsonAsync("api/auth/register", request);
        return response.IsSuccessStatusCode
            ? (true, "Account created. You can now sign in.")
            : (false, await Error(response));
    }

    public async Task LogoutAsync()
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(session.RefreshToken))
            {
                using var response = await Client().PostAsJsonAsync(
                    "api/auth/logout", new { RefreshToken = session.RefreshToken });
            }
        }
        finally { session.Clear(); }
    }

    public async Task<PagedTaskResponse?> GetTasksAsync(
        int page = 1, int pageSize = 100, string? status = null,
        string? priority = null, string? search = null)
    {
        var query = new List<string> {
            $"page={page}", $"pageSize={pageSize}",
            "sortBy=createdAt", "sortDescending=true"
        };
        if (!string.IsNullOrWhiteSpace(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        if (!string.IsNullOrWhiteSpace(priority)) query.Add($"priority={Uri.EscapeDataString(priority)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");

        using var response = await Client(true).GetAsync($"api/tasks?{string.Join("&", query)}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PagedTaskResponse>();
    }

    public async Task<bool> CreateTaskAsync(CreateTaskRequest request)
    {
        using var response = await Client(true).PostAsJsonAsync("api/tasks", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        using var response = await Client(true).PutAsJsonAsync($"api/tasks/{id}", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTaskStatusAsync(int id, string status)
    {
        using var response = await Client(true).PatchAsJsonAsync(
            $"api/tasks/{id}/status", new UpdateTaskStatusRequest { Status = status });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        using var response = await Client(true).DeleteAsync($"api/tasks/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<Tag>> GetTagsAsync()
    {
        using var response = await Client(true).GetAsync("api/tags");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<Tag>>() ?? [];
    }

    public async Task<bool> CreateTagAsync(string name)
    {
        using var response = await Client(true).PostAsJsonAsync("api/tags", new { Name = name });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTagAsync(int id)
    {
        using var response = await Client(true).DeleteAsync($"api/tags/{id}");
        return response.IsSuccessStatusCode;
    }

    private static async Task<string> Error(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body)) return $"HTTP {(int)response.StatusCode}";
        try
        {
            using var json = JsonDocument.Parse(body);
            foreach (var key in new[] { "message", "Message", "detail", "title" })
                if (json.RootElement.TryGetProperty(key, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                    return value.GetString() ?? "Request failed.";
        }
        catch (JsonException) { }
        return $"Request failed (HTTP {(int)response.StatusCode}).";
    }
}
