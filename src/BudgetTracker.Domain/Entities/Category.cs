using System.Collections.Generic;
using BudgetTracker.Domain.Common;

namespace BudgetTracker.Domain.Entities;

/// <summary>
/// Represents an expense category within the budgeting domain.
/// </summary>
public class Category : AuditableEntity
{
    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the category description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets the collection of expenses assigned to this category.
    /// </summary>
    public ICollection<Expense> Expenses { get; private set; } = new HashSet<Expense>();
}
