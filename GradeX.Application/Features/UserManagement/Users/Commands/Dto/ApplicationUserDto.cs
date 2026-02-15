using AutoMapper;
using GradeX.Application.Common.Mappings;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Features.UserManagement.Users.Commands.Dto;


public class ApplicationUserDto : IMapFrom<ApplicationUser>
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Auth0Id { get; set; } // Auth0 User ID
    public string PhoneNumber { get; set; }
    public Guid LKCountryId { get; set; }
    public string CountryCode { get; set; }
    public Guid? SchoolBrancheId { get; set; }

    public List<string> Roles { get; set; } = new(); // List of role names

    public void Mapping(Profile profile)
    {
        profile.CreateMap<ApplicationUser, ApplicationUserDto>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role.Name).ToList()));
    }
}