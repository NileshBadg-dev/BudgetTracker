#nullable enable

using System;
using BudgetTracker.Domain.Common;

namespace BudgetTracker.Domain.Entities;

/// <summary>
/// Represents an income record belonging to a user.
/// </summary>
public class Income : AuditableEntity
{
    /// <summary>
    /// Gets or sets the identifier of the user who owns the income record.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the source of the income.
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the monetary amount of the income.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the date when the income was received.
    /// </summary>
    public DateTime IncomeDate { get; set; }

    /// <summary>
    /// Gets or sets optional notes for the income record.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the user who owns this income record.
    /// </summary>
    public User User { get; set; } = null!;
}
