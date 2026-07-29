using System.Collections.Generic;
using BudgetTracker.Domain.Common;

namespace BudgetTracker.Domain.Entities;

/// <summary>
/// Represents an authenticated application user.
/// </summary>
public class User : AuditableEntity
{
    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hashed password for the user.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets the collection of expenses associated with the user.
    /// </summary>
    public ICollection<Expense> Expenses { get; private set; } = new HashSet<Expense>();

    /// <summary>
    /// Gets the collection of income records associated with the user.
    /// </summary>
    public ICollection<Income> Incomes { get; private set; } = new HashSet<Income>();

    /// <summary>
    /// Gets the collection of refresh tokens associated with the user.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new HashSet<RefreshToken>();
}
