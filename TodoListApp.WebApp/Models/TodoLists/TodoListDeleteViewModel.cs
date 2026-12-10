namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents the confirmation data shown before deleting a to-do list.
/// </summary>
public class TodoListDeleteViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of tasks that will be cascade-deleted with the list.
    /// </summary>
    public int TaskCount { get; set; }
}
