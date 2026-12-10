namespace TodoListApp.WebApp.Models.AssignedTasks;

/// <summary>
/// Sort options for the assigned-tasks list.
/// </summary>
public enum SortOption
{
    /// <summary>
    /// Sort by due date ascending.
    /// </summary>
    DueDateAsc = 0,

    /// <summary>
    /// Sort by due date descending.
    /// </summary>
    DueDateDesc = 1,

    /// <summary>
    /// Sort by title ascending.
    /// </summary>
    TitleAsc = 2,

    /// <summary>
    /// Sort by status.
    /// </summary>
    Status = 3,
}
