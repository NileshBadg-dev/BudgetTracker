#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BudgetTracker.Domain.Entities;

namespace BudgetTracker.Domain.Interfaces;

/// <summary>
/// Defines repository operations specific to <see cref="RefreshToken"/> entities.
/// </summary>
public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    /// <summary>
    /// Gets a refresh token by its token value.
    /// </summary>
    /// <param name="token">The token value to search for.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>The matching refresh token if found; otherwise <see langword="null"/>.</returns>
    Task<RefreshToken?> GetByTokenValueAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active refresh tokens for a specific user.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    /// <returns>A collection of active refresh tokens for the specified user.</returns>
    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revokes a refresh token.
    /// </summary>
    /// <param name="token">The refresh token to revoke.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    Task RevokeAsync(RefreshToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes all expired refresh tokens.
    /// </summary>
    /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
    Task DeleteExpiredAsync(CancellationToken cancellationToken = default);
}
