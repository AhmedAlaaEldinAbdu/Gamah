using Ardalis.Result;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Commands;

public class AssignPermissionToSchoolRoleCommand : IRequest<Result<AssignPermissionToSchoolRoleCommand>>
{
    public string RoleId { get; set; }
    public List<Guid> PermissionIds { get; set; } 
}

public class AssignPermissionToSchoolRoleCommandHandler(
    IGradeXDbContext _context,
    RoleManager<ApplicationRole> _roleManager,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<AssignPermissionToSchoolRoleCommand, Result<AssignPermissionToSchoolRoleCommand>>
{
    public async Task<Result<AssignPermissionToSchoolRoleCommand>> Handle(AssignPermissionToSchoolRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId);
        if (role == null) return Result.Error(_localizer["ROLE_NOT_FOUND"]);

        foreach (var permissionId in request.PermissionIds)
        {
            var permission = await _context.Permissions.FindAsync(permissionId);
            if (permission == null) return Result.Error(_localizer["PERMISSION_NOT_FOUND"]);

            var rolePermission = new RolePermission
            {
                RoleId = request.RoleId,
                PermissionId = permissionId
            };

            _context.RolePermissions.Add(rolePermission);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(request, _localizer["PERMISSIONS_ASSIGNED_SUCCESSFULLY"]);
    }
}