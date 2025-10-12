using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Commands;

public class AssignPermissionToRoleCommand : IRequest<Result<AssignPermissionToRoleCommand>>
{
    public string RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public class AssignPermissionToRoleCommandHandler(
    IGradeXDbContext context,
    RoleManager<ApplicationRole> roleManager)
    : IRequestHandler<AssignPermissionToRoleCommand, Result<AssignPermissionToRoleCommand>>
{
    public async Task<Result<AssignPermissionToRoleCommand>> Handle(AssignPermissionToRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.RoleId);
        if (role == null) Result.Error("ROLE_NOT_FOUND");

        var permission = await context.Permissions.FindAsync(request.PermissionId);
        if (permission == null) Result.Error("PERMISSION_NOT_FOUND");

        var rolePermission = new RolePermission
        {
            RoleId = request.RoleId,
            PermissionId = request.PermissionId
        };

        context.RolePermissions.Add(rolePermission);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(request,"PERMISSION_ASSIGN_SUCCESSFULLY");
    }
}