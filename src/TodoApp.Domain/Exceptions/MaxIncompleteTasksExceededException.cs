namespace TodoApp.Domain.Exceptions;

public class MaxIncompleteTasksExceededException : Exception
{
    public MaxIncompleteTasksExceededException(int userId) 
        : base($"User {userId} already has the maximum of 5 incomplete tasks. Please complete an existing task before marking another as incomplete.")
    {
        UserId = userId;
    }

    public int UserId { get; }
}
