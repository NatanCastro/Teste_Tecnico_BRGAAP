namespace TodoApp.Domain.Exceptions;

public class TodoNotFoundException : Exception
{
    public TodoNotFoundException(int id) 
        : base($"Todo with ID {id} was not found.")
    {
        TodoId = id;
    }

    public int TodoId { get; }
}
