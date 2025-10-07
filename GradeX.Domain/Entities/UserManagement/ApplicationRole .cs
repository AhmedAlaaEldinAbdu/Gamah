using GradeX.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Domain.Entities.UserManagement;

public class ApplicationRole : IdentityRole 
{
    public string Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime? LastModified { get; set; }
    public Guid? LastModifiedById { get; set; }
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}