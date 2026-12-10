using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.AssignedTasks;
using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Handles the list of tasks assigned to the current demo user.
/// </summary>
public class AssignedTasksController : Controller
{
    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssignedTasksController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access tasks.</param>
    public AssignedTasksController(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Displays tasks assigned to the current demo user, with optional filter and sort.
    /// </summary>
    /// <param name="filter">The status filter query value.</param>
    /// <param name="sort">The sort option query value.</param>
    /// <returns>The assigned-tasks index view.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(string? filter, string? sort)
    {
        var statusFilter = ParseFilter(filter);
        var sortOption = ParseSort(sort);

        IQueryable<TodoTask> query = this.dbContext.TodoTasks
            .AsNoTracking()
            .Where(task => task.AssigneeId == DemoUser.Assignee);

        query = ApplyFilter(query, statusFilter);
        query = ApplySort(query, sortOption);

        var items = await query
            .Select(task => new TodoTaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                CreatedDate = task.CreatedDate,
                DueDate = task.DueDate,
                AssigneeId = task.AssigneeId,
                TodoListId = task.TodoListId,
                TodoListTitle = task.TodoList.Title,
            })
            .ToListAsync();

        var viewModel = new AssignedTaskIndexViewModel
        {
            Items = items,
            Filter = statusFilter,
            Sort = sortOption,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Changes the status of a task assigned to the current demo user.
    /// </summary>
    /// <param name="id">The identifier of the task.</param>
    /// <param name="newStatus">The new status to apply.</param>
    /// <param name="filter">The current filter query value to preserve.</param>
    /// <param name="sort">The current sort query value to preserve.</param>
    /// <returns>A redirect to the index page, or <see cref="NotFoundResult"/> when unauthorized or missing.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, TodoTaskStatus newStatus, string? filter, string? sort)
    {
        var task = await this.dbContext.TodoTasks.FindAsync(id);
        if (task is null || task.AssigneeId != DemoUser.Assignee)
        {
            return this.NotFound();
        }

        task.Status = newStatus;
        await this.dbContext.SaveChangesAsync();

        return this.RedirectToAction(
            nameof(this.Index),
            new { filter, sort });
    }

    private static StatusFilter ParseFilter(string? filter)
    {
        if (Enum.TryParse(filter, ignoreCase: true, out StatusFilter parsed))
        {
            return parsed;
        }

        return StatusFilter.Active;
    }

    private static SortOption ParseSort(string? sort)
    {
        if (Enum.TryParse(sort, ignoreCase: true, out SortOption parsed))
        {
            return parsed;
        }

        return SortOption.DueDateAsc;
    }

    private static IQueryable<TodoTask> ApplyFilter(IQueryable<TodoTask> query, StatusFilter filter)
    {
        return filter switch
        {
            StatusFilter.Active => query.Where(task =>
                task.Status == TodoTaskStatus.NotStarted || task.Status == TodoTaskStatus.InProgress),
            StatusFilter.NotStarted => query.Where(task => task.Status == TodoTaskStatus.NotStarted),
            StatusFilter.InProgress => query.Where(task => task.Status == TodoTaskStatus.InProgress),
            StatusFilter.Completed => query.Where(task => task.Status == TodoTaskStatus.Completed),
            StatusFilter.Overdue => query.Where(TodoTaskOverdue.EntityIsOverdue),
            _ => query,
        };
    }

    private static IQueryable<TodoTask> ApplySort(IQueryable<TodoTask> query, SortOption sort)
    {
        return sort switch
        {
            SortOption.DueDateDesc => query.OrderByDescending(task => task.DueDate),
            SortOption.TitleAsc => query.OrderBy(task => task.Title),
            SortOption.Status => query.OrderBy(task => task.Status),
            _ => query.OrderBy(task => task.DueDate),
        };
    }
}
