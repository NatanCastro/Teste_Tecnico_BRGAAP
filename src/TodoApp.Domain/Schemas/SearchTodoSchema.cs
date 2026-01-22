namespace TodoApp.Domain.Schemas;

public class SearchTodoSchema
{
    public string? Title { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public SearchTodoSchemaSortByEnum SortBy { get; set; } = SearchTodoSchemaSortByEnum.Id;
    public SearchTodoSchemaOrderByEnum OrderBy { get; set; } = SearchTodoSchemaOrderByEnum.Asc;
}