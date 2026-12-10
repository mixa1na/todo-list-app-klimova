using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Data;
using TodoListApp.WebApp.Data.Entities;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.TodoLists;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Handles CRUD operations for to-do lists.
/// </summary>
public class TodoListsController : Controller
{
    private const string SuccessMessageKey = "Success";

    private readonly TodoListDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListsController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access to-do lists.</param>
    public TodoListsController(TodoListDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    /// <summary>
    /// Displays to-do lists owned by the current demo user.
    /// </summary>
    /// <returns>The index view with the list of to-do lists.</returns>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await this.dbContext.TodoLists
            .AsNoTracking()
            .Where(list => list.OwnerId == DemoUser.Assignee)
            .Select(list => new TodoListListItemViewModel
            {
                Id = list.Id,
                Title = list.Title,
                Description = list.Description,
                TaskCount = list.Tasks.Count,
            })
            .ToListAsync();

        var viewModel = new TodoListIndexViewModel
        {
            Items = items,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Displays the form used to create a new to-do list.
    /// </summary>
    /// <returns>The create view.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return this.View(new TodoListFormViewModel());
    }

    /// <summary>
    /// Creates a new to-do list.
    /// </summary>
    /// <param name="viewModel">The form values for the new to-do list.</param>
    /// <returns>A redirect to the index page on success; otherwise the create view.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoListFormViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (!this.ModelState.IsValid)
        {
            return this.View(viewModel);
        }

        var todoList = new TodoList
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            OwnerId = DemoUser.Assignee,
        };

        this.dbContext.TodoLists.Add(todoList);
        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "To-do list created successfully.";
        return this.RedirectToAction(nameof(this.Index));
    }

    /// <summary>
    /// Displays the form used to edit an existing to-do list.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to edit.</param>
    /// <returns>The edit view, or <see cref="NotFoundResult"/> when the list does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var todoList = await this.dbContext.TodoLists
            .AsNoTracking()
            .FirstOrDefaultAsync(list => list.Id == id && list.OwnerId == DemoUser.Assignee);

        if (todoList is null)
        {
            return this.NotFound();
        }

        var viewModel = new TodoListFormViewModel
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Updates an existing to-do list.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to update.</param>
    /// <param name="viewModel">The updated form values.</param>
    /// <returns>A redirect to the index page on success; otherwise the edit view or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoListFormViewModel viewModel)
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

        var todoList = await this.dbContext.TodoLists
            .FirstOrDefaultAsync(list => list.Id == id && list.OwnerId == DemoUser.Assignee);
        if (todoList is null)
        {
            return this.NotFound();
        }

        todoList.Title = viewModel.Title;
        todoList.Description = viewModel.Description;

        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "To-do list updated successfully.";
        return this.RedirectToAction(nameof(this.Index));
    }

    /// <summary>
    /// Displays the confirmation page for deleting a to-do list.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>The delete confirmation view, or <see cref="NotFoundResult"/> when missing.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var viewModel = await this.dbContext.TodoLists
            .AsNoTracking()
            .Where(list => list.Id == id && list.OwnerId == DemoUser.Assignee)
            .Select(list => new TodoListDeleteViewModel
            {
                Id = list.Id,
                Title = list.Title,
                Description = list.Description,
                TaskCount = list.Tasks.Count,
            })
            .FirstOrDefaultAsync();

        if (viewModel is null)
        {
            return this.NotFound();
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Deletes a to-do list and its cascade-deleted child tasks.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>A redirect to the index page on success, or not found when missing.</returns>
    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var todoList = await this.dbContext.TodoLists
            .FirstOrDefaultAsync(list => list.Id == id && list.OwnerId == DemoUser.Assignee);
        if (todoList is null)
        {
            return this.NotFound();
        }

        this.dbContext.TodoLists.Remove(todoList);
        await this.dbContext.SaveChangesAsync();

        this.TempData[SuccessMessageKey] = "To-do list deleted successfully.";
        return this.RedirectToAction(nameof(this.Index));
    }
}
