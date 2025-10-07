using GradeX.Domain.Common;

namespace GradeX.Domain.Entities.UserManagement;

public class RolePermission : BaseAuditableEntity
{
    public Guid Id { get; set; }
    public string RoleId { get; set; }
    public Guid PermissionId { get; set; }

    public virtual ApplicationRole Role { get; set; }
    public virtual Permission Permission { get; set; }
}