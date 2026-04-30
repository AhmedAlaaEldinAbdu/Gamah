using GradeX.Domain.Entities.LookUps.City;
using GradeX.Domain.Entities.Notifications;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Domain.Entities.UserManagement;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
    public string Auth0Id { get; set; } 
    public string? CountryCode { get; set; }
    public Guid LKCountryId { get; set; }
    public virtual LKCountries lKCountries { get; set; }
    public Guid? SchoolBrancheId { get; set; }
    public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
    public AppLanguage appLanguage { get; set; }
    public UserType userType { get; set; }
    public Guid? RegionId { get; set; }
    public virtual Region? Region { get; set; }
    public Guid? CityId { get; set; }
    public virtual City? City { get; set; }
    public Guid? LKAttachmentId { get; set; }
    public virtual LKAttachment? LKAttachment { get; set; }

    public string? DistrictName { get; set; } 
    public string? StreetName { get; set; }  
    public string? BuildingNumber { get; set; }

    public double? Latitude { get; set; }        
    public double? Longitude { get; set; }       
    public string? LocationUrl { get; set; }     

    public DateTime Created { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime? LastModified { get; set; }
    public Guid? LastModifiedById { get; set; }
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    public virtual ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

}