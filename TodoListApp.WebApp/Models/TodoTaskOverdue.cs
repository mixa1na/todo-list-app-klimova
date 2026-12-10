using System.Linq.Expressions;
using TodoListApp.WebApp.Data.Entities;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Shared overdue rule for tasks (display highlighting and assigned-task filtering).
/// </summary>
public static class TodoTaskOverdue
{
    private static readonly Expression<Func<TodoTask, bool>> EntityIsOverdueExpression =
        task => task.DueDate < DateTime.UtcNow.Date && task.Status != TodoTaskStatus.Completed;

    private static readonly Func<TodoTask, bool> EntityIsOverdueFunc = EntityIsOverdueExpression.Compile();

    /// <summary>
    /// Gets the EF-translatable predicate: due before today (UTC date) and not completed.
    /// </summary>
    public static Expression<Func<TodoTask, bool>> EntityIsOverdue => EntityIsOverdueExpression;

    /// <summary>
    /// Determines whether a task is overdue using the same rule as <see cref="EntityIsOverdue"/>.
    /// </summary>
    /// <param name="dueDate">The task due date.</param>
    /// <param name="status">The task status.</param>
    /// <returns><see langword="true"/> when the task is overdue; otherwise <see langword="false"/>.</returns>
    public static bool IsOverdue(DateTime dueDate, TodoTaskStatus status)
    {
        return EntityIsOverdueFunc(new TodoTask { DueDate = dueDate, Status = status });
    }
}
