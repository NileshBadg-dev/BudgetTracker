namespace BudgetTracker.Domain.Common;

/// <summary>
/// Represents the shared base entity for domain objects with an integer identifier.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the entity primary key.
    /// </summary>
    public int Id { get; set; }
}
