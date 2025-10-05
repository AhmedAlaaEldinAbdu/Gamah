using Microsoft.AspNetCore.Identity;

namespace GradeX.Domain.Entities.UserManagement;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
    public string Auth0Id { get; set; } // Auth0 User ID (sub claim)
    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
}