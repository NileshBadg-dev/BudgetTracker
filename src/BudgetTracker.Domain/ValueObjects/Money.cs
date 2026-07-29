#nullable enable

using System;
using System.Globalization;

namespace BudgetTracker.Domain.ValueObjects;

/// <summary>
/// Represents an immutable monetary amount. The value object encapsulates a decimal amount
/// and enforces a non-negative invariant.
/// </summary>
public readonly struct Money : IEquatable<Money>
{
    /// <summary>
    /// Gets the monetary amount. This value is immutable after construction.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Money"/> value object.
    /// </summary>
    /// <param name="amount">The monetary amount. Must be zero or positive.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
    public Money(decimal amount)
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");

        Amount = amount;
    }

    /// <summary>
    /// Determines whether the specified <see cref="Money"/> is equal to the current <see cref="Money"/>.
    /// </summary>
    /// <param name="other">The <see cref="Money"/> to compare with this instance.</param>
    public bool Equals(Money other) => Amount == other.Amount;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Money other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Amount.GetHashCode();

    /// <summary>
    /// Equality operator for <see cref="Money"/> value objects.
    /// </summary>
    public static bool operator ==(Money left, Money right) => left.Equals(right);

    /// <summary>
    /// Inequality operator for <see cref="Money"/> value objects.
    /// </summary>
    public static bool operator !=(Money left, Money right) => !(left == right);

    /// <summary>
    /// Returns the amount formatted to two decimal places using invariant culture.
    /// </summary>
    public override string ToString() => Amount.ToString("F2", CultureInfo.InvariantCulture);
}
