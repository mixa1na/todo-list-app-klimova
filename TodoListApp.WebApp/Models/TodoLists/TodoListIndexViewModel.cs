namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents the data displayed on the to-do lists index page.
/// </summary>
public class TodoListIndexViewModel
{
    /// <summary>
    /// Gets or sets the collection of to-do list items to display.
    /// </summary>
    public IReadOnlyList<TodoListListItemViewModel> Items { get; set; } = Array.Empty<TodoListListItemViewModel>();
}
