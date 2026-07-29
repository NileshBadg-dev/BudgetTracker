#nullable enable

using System;
using BudgetTracker.Domain.Common;

namespace BudgetTracker.Domain.Entities;

/// <summary>
/// Represents a refresh token used for authentication session renewal.
/// </summary>
public class RefreshToken : AuditableEntity
{
    /// <summary>
    /// Gets or sets the identifier of the user who owns the refresh token.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the refresh token value.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the refresh token expires.
    /// </summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Gets or sets the user associated with this refresh token.
    /// </summary>
    public User User { get; set; } = null!;
}
