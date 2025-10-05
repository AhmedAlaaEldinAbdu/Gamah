using AutoMapper;
using GradeX.Application.Common.Mappings;
using GradeX.Domain.Entities.UserManagement;


public class RoleDto : IMapFrom<ApplicationRole>
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Guid> PermissionIds { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
    public void Mapping(Profile profile)
    {
        profile.CreateMap<ApplicationRole, RoleDto>()
            .ForMember(dest => dest.Permissions, opt => opt.Ignore())  // 🔹 Ignore PermissionIds in mapping
            .ReverseMap();
        
    }
}