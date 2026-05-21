using Microsoft.AspNetCore.Identity;

namespace GradeX.Domain.Entities.UserManagement;

public class ApplicationRole : IdentityRole
{
    public RoleScope Scope { get; set; }

    // null = system role, value = school-specific role
    public Guid? SchoolBranchId { get; set; }
    public virtual SchoolBranches? SchoolBranch { get; set; }

    public bool IsSystemDefined { get; set; }
    public string Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime? LastModified { get; set; }
    public Guid? LastModifiedById { get; set; }
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}