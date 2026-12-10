using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Handles CRUD operations for tasks within a to-do list.
/// </summary>
public class TodoTasksController : Controller
{
    private const string SuccessMessageKey = "Success";

    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTasksController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access tasks.</param>
    public TodoTasksController(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Displays the tasks that belong to the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the parent to-do list.</param>
    /// <returns>The tasks index view, or <see cref="NotFoundResult"/> when the list is missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int todoListId)
    {
        var todoList = await this.FindOwnedListAsync(todoListId);
        if (todoList is null)
        {
            return this.NotFound();
        }

        var items = await this.dbContext.TodoTasks
            .AsNoTracking()
            .Where(task => task.TodoListId == todoListId)
            .OrderBy(task => task.DueDate)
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
                TodoListTitle = todoList.Title,
            })
            .ToListAsync();

        var viewModel = new TodoTaskIndexViewModel
        {
            TodoListId = todoList.Id,
            TodoListTitle = todoList.Title,
            Items = items,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Displays the details of a single task.
    /// </summary>
    /// <param name="id">The identifier of the task.</param>
    /// <returns>The details view, or <see cref="NotFoundResult"/> when the task is missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var viewModel = await this.dbContext.TodoTasks
            .AsNoTracking()
            .Where(task => task.Id == id
                && (task.TodoList.OwnerId == DemoUser.Assignee || task.AssigneeId == DemoUser.Assignee))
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
            .FirstOrDefaultAsync();

        if (viewModel is null)
        {
            return this.NotFound();
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Displays the form used to create a new task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the parent to-do list.</param>
    /// <returns>The create view, or <see cref="NotFoundResult"/> when the list is missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Create(int todoListId)
    {
        var todoList = await this.FindOwnedListAsync(todoListId);
        if (todoList is null)
        {
            return this.NotFound();
        }

        var viewModel = new TodoTaskFormViewModel
        {
            TodoListId = todoList.Id,
            TodoListTitle = todoList.Title,
            AssigneeId = DemoUser.Assignee,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Creates a new task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the parent to-do list.</param>
    /// <param name="viewModel">The form values for the new task.</param>
    /// <returns>A redirect to the tasks index on success; otherwise the create view or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int todoListId, TodoTaskFormViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (todoListId != viewModel.TodoListId)
        {
            return this.NotFound();
        }

        var todoList = await this.FindOwnedListAsync(todoListId);
        if (todoList is null)
        {
            return this.NotFound();
        }

        // US07 / US11: a newly created task is assigned to the user who created it.
        viewModel.AssigneeId = DemoUser.Assignee;
        this.ModelState.Remove(nameof(TodoTaskFormViewModel.AssigneeId));

        if (!this.ModelState.IsValid)
        {
            viewModel.TodoListTitle = todoList.Title;
            return this.View(viewModel);
        }

        var task = new TodoTask
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            DueDate = viewModel.DueDate,
            AssigneeId = DemoUser.Assignee,
            Status = viewModel.Status,
            CreatedDate = DateTime.UtcNow,
            TodoListId = todoListId,
        };

        this.dbContext.TodoTasks.Add(task);
        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "Task created successfully.";
        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }

    /// <summary>
    /// Displays the form used to edit an existing task.
    /// </summary>
    /// <param name="id">The identifier of the task to edit.</param>
    /// <returns>The edit view, or <see cref="NotFoundResult"/> when the task is missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var viewModel = await this.dbContext.TodoTasks
            .AsNoTracking()
            .Where(task => task.Id == id && task.TodoList.OwnerId == DemoUser.Assignee)
            .Select(task => new TodoTaskFormViewModel
            {
                Id = task.Id,
                TodoListId = task.TodoListId,
                TodoListTitle = task.TodoList.Title,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                AssigneeId = task.AssigneeId,
                Status = task.Status,
            })
            .FirstOrDefaultAsync();

        if (viewModel is null)
        {
            return this.NotFound();
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="id">The identifier of the task to update.</param>
    /// <param name="viewModel">The updated form values.</param>
    /// <returns>A redirect to the details page on success; otherwise the edit view or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoTaskFormViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (id != viewModel.Id)
        {
            return this.NotFound();
        }

        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var task = await this.dbContext.TodoTasks
            .Include(entity => entity.TodoList)
            .FirstOrDefaultAsync(entity => entity.Id == id && entity.TodoList.OwnerId == DemoUser.Assignee);
        if (task is null)
        {
            return this.NotFound();
        }

        task.Title = viewModel.Title;
        task.Description = viewModel.Description;
        task.DueDate = viewModel.DueDate;
        task.AssigneeId = viewModel.AssigneeId;
        task.Status = viewModel.Status;

        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "Task updated successfully.";
        return this.RedirectToAction(nameof(this.Details), new { id });
    }

    /// <summary>
    /// Displays the confirmation page for deleting a task.
    /// </summary>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>The delete confirmation view, or <see cref="NotFoundResult"/> when missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var viewModel = await this.dbContext.TodoTasks
            .AsNoTracking()
            .Where(task => task.Id == id && task.TodoList.OwnerId == DemoUser.Assignee)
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
            .FirstOrDefaultAsync();

        if (viewModel is null)
        {
            return this.NotFound();
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Deletes a task.
    /// </summary>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>A redirect to the parent list's tasks index on success, or not found when missing.</returns>
    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await this.dbContext.TodoTasks
            .Include(entity => entity.TodoList)
            .FirstOrDefaultAsync(entity => entity.Id == id && entity.TodoList.OwnerId == DemoUser.Assignee);
        if (task is null)
        {
            return this.NotFound();
        }

        var todoListId = task.TodoListId;
        this.dbContext.TodoTasks.Remove(task);
        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "Task deleted successfully.";
        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }

    private async Task<TodoList?> FindOwnedListAsync(int todoListId)
    {
        return await this.dbContext.TodoLists
            .AsNoTracking()
            .FirstOrDefaultAsync(list => list.Id == todoListId && list.OwnerId == DemoUser.Assignee);
    }
}
