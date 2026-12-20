
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TaskFlow.Api.DTOs.Tasks;
using TaskFlow.Api.Entities;
using TaskFlow.Tests.Infrastructure;

namespace TaskFlow.Tests;

public class TaskIntegrationTests
{
    private static async Task<(TaskFlowWebApplicationFactory Factory, HttpClient Client)>
        CreateClientAsync()
    {
        var factory = new TaskFlowWebApplicationFactory();
        await factory.InitializeDatabaseAsync();

        return (factory, factory.CreateClient());
    }

    private static object RegisterRequest(string username, string email) => new
    {
        Username = username,
        Email = email,
        Password = "StrongPassword123!"
    };

    private static async Task<string> RegisterAndLoginAsync(
        HttpClient client,
        string username = "testuser",
        string email = "test@example.com")
    {
        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            RegisterRequest(username, email));

        registerResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                Email = email,
                Password = "StrongPassword123!"
            });

        loginResponse.EnsureSuccessStatusCode();

        var loginBody =
            await loginResponse.Content.ReadFromJsonAsync<JsonElement>();

        var accessToken = loginBody.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        return accessToken!;
    }

    private static object CreateTaskRequest(
        string title = "Test task",
        string description = "Test description",
        string priority = "Medium") => new
    {
        Title = title,
        Description = description,
        Priority = priority
    };

    private static async Task<int> CreateTaskAsync(
        HttpClient client,
        string title = "Test task",
        string description = "Test description",
        string priority = "Medium")
    {
        var response = await client.PostAsJsonAsync(
            "/api/tasks",
            CreateTaskRequest(title, description, priority));

        response.EnsureSuccessStatusCode();

        var body =
            await response.Content.ReadFromJsonAsync<JsonElement>();

        return body.GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task GetTasks_WithoutAuthentication_ReturnsUnauthorized()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            var response = await client.GetAsync("/api/tasks");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task CreateTask_WithValidData_ReturnsCreated()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var response = await client.PostAsJsonAsync(
                "/api/tasks",
                CreateTaskRequest());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.True(body.GetProperty("id").GetInt32() > 0);
            Assert.Equal("Test task", body.GetProperty("title").GetString());
            Assert.Equal(
                "Test description",
                body.GetProperty("description").GetString());
        }
    }

    [Fact]
    public async Task GetTask_WithExistingId_ReturnsTask()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var taskId = await CreateTaskAsync(client);

            var response = await client.GetAsync($"/api/tasks/{taskId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(taskId, body.GetProperty("id").GetInt32());
            Assert.Equal("Test task", body.GetProperty("title").GetString());
        }
    }

    [Fact]
    public async Task GetTask_WithNonExistingId_ReturnsNotFound()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var response = await client.GetAsync("/api/tasks/999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task GetTask_BelongingToAnotherUser_ReturnsNotFound()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(
                client,
                "firstuser",
                "first@example.com");

            var taskId = await CreateTaskAsync(client);

            // Replace the authenticated user with another account.
            client.DefaultRequestHeaders.Authorization = null;

            await RegisterAndLoginAsync(
                client,
                "seconduser",
                "second@example.com");

            var response = await client.GetAsync($"/api/tasks/{taskId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task UpdateTask_WithValidData_ReturnsUpdatedTask()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var taskId = await CreateTaskAsync(client);

            var updateRequest = new
            {
                Title = "Updated task",
                Description = "Updated description",
                Status = "InProgress",
                Priority = "High",
                DueDate = (DateTime?)null
            };

            var response = await client.PutAsJsonAsync(
                $"/api/tasks/{taskId}",
                updateRequest);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                "Updated task",
                body.GetProperty("title").GetString());
        }
    }

    [Fact]
    public async Task UpdateTaskStatus_WithValidData_ReturnsUpdatedStatus()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var taskId = await CreateTaskAsync(client);

            var response = await client.PatchAsJsonAsync(
                $"/api/tasks/{taskId}/status",
                new { Status = "Completed" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                "Completed",
                body.GetProperty("status").GetString());
        }
    }

    [Fact]
    public async Task DeleteTask_WithExistingId_ReturnsNoContent()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var taskId = await CreateTaskAsync(client);

            var deleteResponse =
                await client.DeleteAsync($"/api/tasks/{taskId}");

            Assert.Equal(
                HttpStatusCode.NoContent,
                deleteResponse.StatusCode);

            var getResponse =
                await client.GetAsync($"/api/tasks/{taskId}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                getResponse.StatusCode);
        }
    }

    [Fact]
    public async Task DeleteTask_BelongingToAnotherUser_ReturnsNotFound()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(
                client,
                "firstuser",
                "first@example.com");

            var taskId = await CreateTaskAsync(client);

            client.DefaultRequestHeaders.Authorization = null;

            await RegisterAndLoginAsync(
                client,
                "seconduser",
                "second@example.com");

            var response =
                await client.DeleteAsync($"/api/tasks/{taskId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task GetTasks_WithStatusFilter_ReturnsOnlyMatchingTasks()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            var firstTaskId = await CreateTaskAsync(client, "Task one");
            var secondTaskId = await CreateTaskAsync(client, "Task two");

            await client.PatchAsJsonAsync(
                $"/api/tasks/{secondTaskId}/status",
                new { Status = "Completed" });

            var response = await client.GetAsync(
                "/api/tasks?status=Completed");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            var items = body.GetProperty("items").EnumerateArray().ToList();

            Assert.Single(items);
            Assert.Equal(
                secondTaskId,
                items[0].GetProperty("id").GetInt32());
            Assert.NotEqual(firstTaskId, secondTaskId);
        }
    }

    [Fact]
    public async Task GetTasks_WithPriorityFilter_ReturnsOnlyMatchingTasks()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            await CreateTaskAsync(client, "Low task", priority: "Low");
            var highTaskId = await CreateTaskAsync(
                client,
                "High task",
                priority: "High");

            var response = await client.GetAsync(
                "/api/tasks?priority=High");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            var items = body.GetProperty("items").EnumerateArray().ToList();

            Assert.Single(items);
            Assert.Equal(
                highTaskId,
                items[0].GetProperty("id").GetInt32());
        }
    }

    [Fact]
    public async Task GetTasks_WithSearch_ReturnsMatchingTasks()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            await CreateTaskAsync(
                client,
                "Learn ASP.NET",
                "Build a backend API");

            await CreateTaskAsync(
                client,
                "Learn Docker",
                "Containerize applications");

            var response = await client.GetAsync(
                "/api/tasks?search=Docker");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            var items = body.GetProperty("items").EnumerateArray().ToList();

            Assert.Single(items);
            Assert.Equal(
                "Learn Docker",
                items[0].GetProperty("title").GetString());
        }
    }

    [Fact]
    public async Task GetTasks_WithPagination_ReturnsCorrectPage()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            await CreateTaskAsync(client, "Task one");
            await CreateTaskAsync(client, "Task two");
            await CreateTaskAsync(client, "Task three");

            var response = await client.GetAsync(
                "/api/tasks?page=1&pageSize=2");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            var items = body.GetProperty("items").EnumerateArray().ToList();

            Assert.Equal(2, items.Count);
            Assert.Equal(1, body.GetProperty("page").GetInt32());
            Assert.Equal(2, body.GetProperty("pageSize").GetInt32());
            Assert.Equal(3, body.GetProperty("totalCount").GetInt32());
            Assert.Equal(2, body.GetProperty("totalPages").GetInt32());
            Assert.True(body.GetProperty("hasNextPage").GetBoolean());
            Assert.False(body.GetProperty("hasPreviousPage").GetBoolean());
        }
    }

    [Fact]
    public async Task GetTasks_WithSorting_ReturnsTasksInRequestedOrder()
    {
        var (factory, client) = await CreateClientAsync();
        using (factory)
        using (client)
        {
            await RegisterAndLoginAsync(client);

            await CreateTaskAsync(client, "Alpha");
            await CreateTaskAsync(client, "Charlie");
            await CreateTaskAsync(client, "Bravo");

            var response = await client.GetAsync(
                "/api/tasks?sortBy=title&sortDescending=false");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body =
                await response.Content.ReadFromJsonAsync<JsonElement>();

            var titles = body.GetProperty("items")
                .EnumerateArray()
                .Select(item => item.GetProperty("title").GetString())
                .ToList();

            Assert.Equal(
                new[] { "Alpha", "Bravo", "Charlie" },
                titles);
        }
    }
}
