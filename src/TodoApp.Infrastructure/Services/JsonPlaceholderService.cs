using System.Text.Json;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Infrastructure.Services;

public class JsonPlaceholderService : IJsonPlaceholderService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://jsonplaceholder.typicode.com/todos";

    public JsonPlaceholderService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Todo>> FetchTodosAsync()
    {
        var response = await _httpClient.GetAsync(BaseUrl);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var todos = JsonSerializer.Deserialize<List<JsonPlaceholderTodo>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return todos?.Select(t => new Todo
        {
            Id = t.Id,
            UserId = t.UserId,
            Title = t.Title,
            Completed = t.Completed
        }) ?? [];
    }

    private class JsonPlaceholderTodo
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
    }
}
