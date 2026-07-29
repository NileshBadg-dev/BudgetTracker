#nullable enable

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BudgetTracker.Domain.Entities;

namespace BudgetTracker.Domain.Interfaces;

/// <summary>
/// Defines repository operations specific to <see cref="Expense"/> entities.
/// </summary>
public interface IExpenseRepository : IRepository<Expense>
{
    /// <summary>
    /// Gets all expenses belonging to a specific user.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of expenses for the specified user.</returns>
    Task<IReadOnlyList<Expense>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all expenses for a specific category.
    /// </summary>
    /// <param name="categoryId">The identifier of the category.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of expenses for the specified category.</returns>
    Task<IReadOnlyList<Expense>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all expenses within the specified date range.
    /// </summary>
    /// <param name="startDate">The inclusive start date.</param>
    /// <param name="endDate">The inclusive end date.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of expenses that fall within the specified range.</returns>
    Task<IReadOnlyList<Expense>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
