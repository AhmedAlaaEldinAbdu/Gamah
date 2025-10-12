using AutoMapper;
using GradeX.Application.Common.Mappings;

namespace GradeX.Application.Features.UserManagement.Permission.Dtos;

public class PermissionDto : IMapFrom<Domain.Entities.UserManagement.Permission>
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public string Category { get; set; }  // Category of the permission
    public string ArabicName { get; set; }
    public string EnglishName { get; set; }
    public void Mapping(Profile profile)
    {
        profile.CreateMap<Domain.Entities.UserManagement.Permission, PermissionDto>().ReverseMap();
    }
}