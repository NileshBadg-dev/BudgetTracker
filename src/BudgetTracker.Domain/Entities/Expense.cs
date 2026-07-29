#nullable enable

using System;
using BudgetTracker.Domain.Common;

namespace BudgetTracker.Domain.Entities;

/// <summary>
/// Represents a user expense record within the budgeting domain.
/// </summary>
public class Expense : AuditableEntity
{
    /// <summary>
    /// Gets or sets the identifier of the user who owns the expense.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the category assigned to the expense.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the title or description of the expense.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the monetary amount of the expense.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the date when the expense occurred.
    /// </summary>
    public DateTime ExpenseDate { get; set; }

    /// <summary>
    /// Gets or sets optional notes for the expense.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the user who owns this expense.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Gets or sets the category assigned to this expense.
    /// </summary>
    public Category Category { get; set; } = null!;
}
