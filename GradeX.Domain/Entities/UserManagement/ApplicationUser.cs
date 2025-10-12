using Microsoft.AspNetCore.Identity;

namespace GradeX.Domain.Entities.UserManagement;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
    public string Auth0Id { get; set; } // Auth0 User ID (sub claim)
    public Guid LKCountryId { get; set; }
    public virtual LKCountries lKCountries { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime? LastModified { get; set; }
    public Guid? LastModifiedById { get; set; }
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
}