using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskFlow.Tests.Infrastructure;

namespace TaskFlow.Tests;

public class AuthIntegrationTests
{
    private static async Task<(TaskFlowWebApplicationFactory Factory, HttpClient Client)>
        CreateClientAsync()
    {
        var factory = new TaskFlowWebApplicationFactory();
        await factory.InitializeDatabaseAsync();

        return (factory, factory.CreateClient());
    }

    private static object ValidRegisterRequest() => new
    {
        Username = "testuser",
        Email = "test@example.com",
        Password = "StrongPassword123!"
    };

    [Fact]
    public async Task Register_WithValidData_ReturnsCreated()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            var response = await client.PostAsJsonAsync(
                "/api/auth/register",
                ValidRegisterRequest());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal("testuser", body.GetProperty("username").GetString());
            Assert.Equal("test@example.com", body.GetProperty("email").GetString());
            Assert.True(body.GetProperty("id").ValueKind != JsonValueKind.Undefined);
        }
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsConflict()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await client.PostAsJsonAsync(
                "/api/auth/register",
                ValidRegisterRequest());

            var duplicateRequest = new
            {
                Username = "anotheruser",
                Email = "test@example.com",
                Password = "StrongPassword123!"
            };

            var response = await client.PostAsJsonAsync(
                "/api/auth/register",
                duplicateRequest);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
    }

    [Fact]
    public async Task Register_WithInvalidData_ReturnsBadRequest()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            var invalidRequest = new
            {
                Username = "ab",
                Email = "not-an-email",
                Password = "123"
            };

            var response = await client.PostAsJsonAsync(
                "/api/auth/register",
                invalidRequest);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await client.PostAsJsonAsync(
                "/api/auth/register",
                ValidRegisterRequest());

            var loginRequest = new
            {
                Email = "test@example.com",
                Password = "StrongPassword123!"
            };

            var response = await client.PostAsJsonAsync(
                "/api/auth/login",
                loginRequest);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.False(string.IsNullOrWhiteSpace(
                body.GetProperty("accessToken").GetString()));

            Assert.False(string.IsNullOrWhiteSpace(
                body.GetProperty("refreshToken").GetString()));
        }
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await client.PostAsJsonAsync(
                "/api/auth/register",
                ValidRegisterRequest());

            var loginRequest = new
            {
                Email = "test@example.com",
                Password = "WrongPassword123!"
            };

            var response = await client.PostAsJsonAsync(
                "/api/auth/login",
                loginRequest);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewTokens()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await client.PostAsJsonAsync(
                "/api/auth/register",
                ValidRegisterRequest());

            var loginResponse = await client.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "test@example.com",
                    Password = "StrongPassword123!"
                });

            var loginBody =
                await loginResponse.Content.ReadFromJsonAsync<JsonElement>();

            var refreshToken =
                loginBody.GetProperty("refreshToken").GetString();

            var refreshResponse = await client.PostAsJsonAsync(
                "/api/auth/refresh",
                new { RefreshToken = refreshToken });

            Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);

            var refreshBody =
                await refreshResponse.Content.ReadFromJsonAsync<JsonElement>();

            Assert.False(string.IsNullOrWhiteSpace(
                refreshBody.GetProperty("accessToken").GetString()));

            Assert.False(string.IsNullOrWhiteSpace(
                refreshBody.GetProperty("refreshToken").GetString()));
        }
    }
}