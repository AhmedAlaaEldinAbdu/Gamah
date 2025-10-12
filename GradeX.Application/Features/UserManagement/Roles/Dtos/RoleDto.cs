using AutoMapper;
using GradeX.Application.Common.Mappings;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Entities.UserManagement;


public class RoleDto : IMapFrom<ApplicationRole>
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<PermissionDto> Permissions { get; set; } = new();
    public void Mapping(Profile profile)
    {
        profile.CreateMap<ApplicationRole, RoleDto>()
            .ForMember(dest => dest.Permissions, opt => opt.Ignore())  // 🔹 Ignore PermissionIds in mapping
            .ReverseMap();
        
    }
}