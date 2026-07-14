namespace Domain.Common;

/// <summary>
/// Base type for all persistent entities. Exposes the surrogate primary key.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}

/// <summary>
/// Base type for entities that track auditing information
/// (who created/modified the record and when).
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
}
