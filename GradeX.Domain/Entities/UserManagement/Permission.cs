using GradeX.Domain.Enums;

namespace GradeX.Domain.Entities.UserManagement;

public class Permission
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public PermissionCategory Category { get; set; }   
}