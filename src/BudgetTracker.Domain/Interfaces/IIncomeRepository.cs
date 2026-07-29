#nullable enable

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BudgetTracker.Domain.Entities;

namespace BudgetTracker.Domain.Interfaces;

/// <summary>
/// Defines repository operations specific to <see cref="Income"/> entities.
/// </summary>
public interface IIncomeRepository : IRepository<Income>
{
    /// <summary>
    /// Gets all incomes belonging to a specific user.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of incomes for the specified user.</returns>
    Task<IReadOnlyList<Income>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all incomes within the specified date range.
    /// </summary>
    /// <param name="startDate">The inclusive start date.</param>
    /// <param name="endDate">The inclusive end date.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of incomes that fall within the specified range.</returns>
    Task<IReadOnlyList<Income>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
