using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Models.AssignedTasks;

/// <summary>
/// Represents the data displayed on the assigned-tasks index page.
/// </summary>
public class AssignedTaskIndexViewModel
{
    /// <summary>
    /// Gets or sets the tasks assigned to the current demo user.
    /// </summary>
    public IReadOnlyList<TodoTaskViewModel> Items { get; set; } = Array.Empty<TodoTaskViewModel>();

    /// <summary>
    /// Gets or sets the currently applied status filter.
    /// </summary>
    [Display(Name = "Filter")]
    public StatusFilter Filter { get; set; } = StatusFilter.Active;

    /// <summary>
    /// Gets or sets the currently applied sort option.
    /// </summary>
    [Display(Name = "Sort")]
    public SortOption Sort { get; set; } = SortOption.DueDateAsc;
}
