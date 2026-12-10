namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Represents the data displayed on the tasks index page for a to-do list.
/// </summary>
public class TodoTaskIndexViewModel
{
    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the title of the parent to-do list.
    /// </summary>
    public string TodoListTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the tasks that belong to the to-do list.
    /// </summary>
    public IReadOnlyList<TodoTaskViewModel> Items { get; set; } = Array.Empty<TodoTaskViewModel>();
}
