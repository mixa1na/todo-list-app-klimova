namespace TodoListApp.WebApp.Models.AssignedTasks;

/// <summary>
/// Filter options for the assigned-tasks list.
/// </summary>
public enum StatusFilter
{
    /// <summary>
    /// Show active tasks (Not Started or In Progress). Default per US12.
    /// </summary>
    Active = 0,

    /// <summary>
    /// Show all assigned tasks.
    /// </summary>
    All = 1,

    /// <summary>
    /// Show tasks that have not been started.
    /// </summary>
    NotStarted = 2,

    /// <summary>
    /// Show tasks that are in progress.
    /// </summary>
    InProgress = 3,

    /// <summary>
    /// Show completed tasks.
    /// </summary>
    Completed = 4,

    /// <summary>
    /// Show overdue tasks that are not completed.
    /// </summary>
    Overdue = 5,
}
