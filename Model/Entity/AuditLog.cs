using CrudApi.Model.Enum;


namespace CrudApi.Model.Entity;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntityName { get; set; }
    public required string EntityId { get; set; }

    public AuditAction Action { get; set; }
    public Guid? UserId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}