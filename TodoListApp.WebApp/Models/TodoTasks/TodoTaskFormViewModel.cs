using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Models.TodoTasks;

/// <summary>
/// Represents the create and edit form for a to-do task.
/// </summary>
public class TodoTaskFormViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task. Used only on edit.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the title of the parent to-do list (display only).
    /// </summary>
    [Display(Name = "To-do List")]
    public string TodoListTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required]
    [StringLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the task.
    /// </summary>
    [Required]
    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the due date of the task.
    /// </summary>
    [Required]
    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; } = DateTime.UtcNow.Date;

    /// <summary>
    /// Gets or sets the identifier of the assigned user.
    /// </summary>
    [Required]
    [StringLength(450)]
    [Display(Name = "Assignee")]
    public string AssigneeId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the current status of the task.
    /// </summary>
    [Required]
    [Display(Name = "Status")]
    [EnumDataType(typeof(TodoTaskStatus))]
    public TodoTaskStatus Status { get; set; } = TodoTaskStatus.NotStarted;
}
