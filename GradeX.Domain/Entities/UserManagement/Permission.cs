namespace GradeX.Domain.Entities.UserManagement;

public class Permission : BaseAuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Enums.Enums Category { get; set; }
}