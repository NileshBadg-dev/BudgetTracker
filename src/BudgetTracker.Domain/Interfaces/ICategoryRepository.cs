using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BudgetTracker.Domain.Entities;

namespace BudgetTracker.Domain.Interfaces;

/// <summary>
/// Defines repository operations specific to <see cref="Category"/> entities.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    /// <summary>
    /// Gets a category by its name.
    /// </summary>
    /// <param name="name">The category name.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>The category if found; otherwise null.</returns>
    Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether a category with the specified name already exists.
    /// </summary>
    /// <param name="name">The category name.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>True if a category with the name exists; otherwise false.</returns>
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all categories along with their associated expenses.
    /// </summary>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of categories including their expense navigation properties.</returns>
    Task<IEnumerable<Category>> GetAllWithExpensesAsync(CancellationToken cancellationToken = default);
}
