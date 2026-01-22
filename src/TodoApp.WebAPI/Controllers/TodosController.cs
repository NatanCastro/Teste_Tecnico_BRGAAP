using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs;
using TodoApp.Application.Services;
using TodoApp.Domain.Schemas;

namespace TodoApp.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    /// <summary>
    /// Get all todos with optional pagination, filtering, and sorting
    /// </summary>
    /// <param name="query">Filter by title (optional)</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10, max: 100)</param>
    /// <param name="orderBy">Sort field (id, userid, title, iscompleted)</param>
    /// <param name="sortBy">Sort order (asc, desc)</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TodoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TodoDto>>> GetTodos(
        [FromQuery] string? query = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string orderBy = "id",
        [FromQuery] string sortBy = "asc")
    {
        var searchSchema = new SearchTodoSchema
        {
            Title = query,
            Page = pageNumber,
            PageSize = pageSize,
            SortBy = ParseSortBy(orderBy),
            OrderBy = ParseOrderBy(sortBy)
        };

        var result = await _todoService.GetTodosAsync(searchSchema);
        return Ok(result);
    }

    /// <summary>
    /// Sync todos from JSONPlaceholder API
    /// </summary>
    [HttpPost("sync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SyncTodos()
    {
        await _todoService.SyncTodosAsync();
        return Ok(new { message = "Todos synchronized successfully" });
    }

    /// <summary>
    /// Get a specific todo by ID
    /// </summary>
    /// <param name="id">Todo ID</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> GetTodoById(int id)
    {
        var todo = await _todoService.GetTodoByIdAsync(id);
        return Ok(todo);
    }

    /// <summary>
    /// Update the completed status of a todo
    /// </summary>
    /// <param name="id">Todo ID</param>
    /// <param name="request">Update request containing the completed status</param>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> UpdateTodo(int id, [FromBody] UpdateTodoRequest request)
    {
        var todo = await _todoService.UpdateTodoAsync(id, request);
        return Ok(todo);
    }


    private static SearchTodoSchemaSortByEnum ParseSortBy(string sort)
    {
        return sort.ToLower() switch
        {
            "userid" => SearchTodoSchemaSortByEnum.UserId,
            "title" => SearchTodoSchemaSortByEnum.Title,
            "iscompleted" or "completed" => SearchTodoSchemaSortByEnum.IsCompleted,
            _ => SearchTodoSchemaSortByEnum.Id
        };
    }

    private static SearchTodoSchemaOrderByEnum ParseOrderBy(string order)
    {
        return order.ToLower() switch
        {
            "desc" => SearchTodoSchemaOrderByEnum.Desc,
            _ => SearchTodoSchemaOrderByEnum.Asc
        };
    }
}
