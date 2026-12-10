using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.TodoLists;

/// <summary>
/// Represents the create and edit form for a to-do list.
/// </summary>
public class TodoListFormViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list. Used only on edit.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    [Required]
    [StringLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    [Required]
    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;
}
