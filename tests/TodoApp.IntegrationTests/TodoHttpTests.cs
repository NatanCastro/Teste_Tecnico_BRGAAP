using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.IntegrationTests;

[Collection("Sequential")]
public class TodoHttpTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
  private readonly HttpClient _httpClient;
  private readonly CustomWebApplicationFactory _factory;

  public TodoHttpTests(CustomWebApplicationFactory factory)
  {
    _factory = factory;
    _httpClient = factory.CreateClient();
  }

  private static List<Todo> GetTestTodos()
  {
    var jsonPath = Path.Combine(AppContext.BaseDirectory, "TodoTestDataset.json");
    var jsonContent = File.ReadAllText(jsonPath);

    var options = new JsonSerializerOptions
    {
      PropertyNameCaseInsensitive = true
    };

    var dataset = JsonSerializer.Deserialize<TodoDataset>(jsonContent, options);
    return dataset?.Todos ?? new List<Todo>();
  }

  private class TodoDataset
  {
    public List<Todo> Todos { get; set; } = new();
  }

  public async Task InitializeAsync()
  {
    // Clear and populate database before each test
    using var scope = _factory.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

    // Ensure database is created
    await dbContext.Database.EnsureCreatedAsync();

    // Clear existing data
    var existingTodos = dbContext.Todos.ToList();
    if (existingTodos.Any())
    {
      dbContext.Todos.RemoveRange(existingTodos);
      await dbContext.SaveChangesAsync();
    }

    // Add test data
    await dbContext.Todos.AddRangeAsync(GetTestTodos());
    await dbContext.SaveChangesAsync();
  }

  public Task DisposeAsync()
  {
    // Cleanup after each test if needed
    return Task.CompletedTask;
  }

  [Fact]
  public async Task GetTodos_ShouldReturnAllTodos()
  {
    // Act
    var response = await _httpClient.GetAsync("/api/todos?pageNumber=1&pageSize=200");

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var result = await response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();
    Assert.NotNull(result);
    Assert.Equal(200, result.TotalCount);
  }

  [Fact]
  public async Task GetTodoById_WhenValidId_ShouldReturnTodo()
  {
    // Arrange
    var id = 1;

    // Act
    var response = await _httpClient.GetAsync($"/api/todos/{id}");

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<TodoDto>();
    Assert.NotNull(result);
    Assert.Equal(id, result.Id);
  }

  [Fact]
  public async Task GetTodos_ShouldReturnPaginatedResults()
  {
    // Arrange
    var url = "/api/todos?pageNumber=1&pageSize=15";

    // Act
    var response = await _httpClient.GetAsync(url);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();
    Assert.NotNull(result);
    Assert.True(result.Items.Count() <= 15);
    Assert.Equal(1, result.Page);
    Assert.Equal(15, result.PageSize);
  }

  [Fact]
  public async Task GetTodos_WithTitleFilter_ShouldReturnFilteredResults()
  {
    // Arrange
    var url = "/api/todos?query=delectus&pageNumber=1&pageSize=10";

    // Act
    var response = await _httpClient.GetAsync(url);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();
    Assert.NotNull(result);
    Assert.All(result.Items, todo =>
        Assert.Contains("delectus", todo.Title, StringComparison.OrdinalIgnoreCase));
  }

  [Fact]
  public async Task GetTodos_WithSorting_ShouldReturnSortedResults()
  {
    // Arrange
    var url = "/api/todos?orderBy=userid&sortBy=asc&pageNumber=1&pageSize=10";

    // Act
    var response = await _httpClient.GetAsync(url);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();
    Assert.NotNull(result);
    Assert.True(result.Items.Count() > 0);

    var userIds = result.Items.Select(t => t.UserId).ToList();
    Assert.Equal(userIds.OrderBy(x => x).ToList(), userIds);
  }

  [Fact]
  public async Task UpdateTodo_WhenUserHas5IncompleteTasks_ShouldReturn400()
  {
    // Arrange - User 4 has exactly 5 incomplete tasks in JSON dataset (IDs 62, 64, 65, 66, 67)
    // First verify user 4 has a completed task we can try to mark incomplete
    var completedTaskForUser4 = 61; // This is a completed task for user 4

    var request = new UpdateTodoRequest { Completed = false };

    // Act - Try to mark a completed task as incomplete (should fail because user already has 5 incomplete)
    var response = await _httpClient.PutAsJsonAsync($"/api/todos/{completedTaskForUser4}", request);

    // Assert
    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task UpdateTodo_WhenMarkingAsCompleted_ShouldReturn200()
  {
    // Arrange - Use a known incomplete todo from test data
    var incompleteTodoId = 1; // We know this is incomplete from our test data
    var request = new UpdateTodoRequest { Completed = true };

    // Act
    var response = await _httpClient.PutAsJsonAsync($"/api/todos/{incompleteTodoId}", request);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<TodoDto>();
    Assert.NotNull(result);
    Assert.True(result.Completed);
    Assert.Equal(incompleteTodoId, result.Id);
  }

  [Fact]
  public async Task GetTodoById_WhenInvalidId_ShouldReturn404()
  {
    // Arrange
    var invalidId = 999999;

    // Act
    var response = await _httpClient.GetAsync($"/api/todos/{invalidId}");

    // Assert
    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task GetTodos_WithMultiplePages_ShouldReturnCorrectPagination()
  {
    // Arrange
    var page1Url = "/api/todos?pageNumber=1&pageSize=10";
    var page2Url = "/api/todos?pageNumber=2&pageSize=10";

    // Act
    var page1Response = await _httpClient.GetAsync(page1Url);
    var page2Response = await _httpClient.GetAsync(page2Url);

    // Assert
    Assert.Equal(HttpStatusCode.OK, page1Response.StatusCode);
    Assert.Equal(HttpStatusCode.OK, page2Response.StatusCode);

    var page1Result = await page1Response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();
    var page2Result = await page2Response.Content.ReadFromJsonAsync<PagedResult<TodoDto>>();

    Assert.NotNull(page1Result);
    Assert.NotNull(page2Result);
    Assert.Equal(1, page1Result.Page);
    Assert.Equal(2, page2Result.Page);

    // Ensure page 1 and page 2 have different items
    var page1Ids = page1Result.Items.Select(t => t.Id).ToHashSet();
    var page2Ids = page2Result.Items.Select(t => t.Id).ToHashSet();
    Assert.DoesNotContain(page2Ids, id => page1Ids.Contains(id));
  }
}
