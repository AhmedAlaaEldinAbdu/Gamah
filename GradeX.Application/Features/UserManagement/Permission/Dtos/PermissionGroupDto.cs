namespace GradeX.Application.Features.UserManagement.Permission.Dtos;

public class PermissionGroupDto
{
    public string Module { get; set; }
    public List<PermissionDto> Permissions { get; set; } 
}