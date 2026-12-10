namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents a single to-do list row on the index page.
/// </summary>
public class TodoListListItemViewModel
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
    /// Gets or sets the number of tasks that belong to the to-do list.
    /// </summary>
    public int TaskCount { get; set; }
}
