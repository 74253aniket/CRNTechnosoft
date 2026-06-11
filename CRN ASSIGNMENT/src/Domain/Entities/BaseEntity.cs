namespace Domain.Entities;

/// <summary>
/// Base entity providing audit and soft-delete fields for all domain entities.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public bool IsDeleted { get; set; }
}
