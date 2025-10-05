using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Domain.Entities.UserManagement;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Commands;

public class AssignPermissionToRoleCommand : IRequest<bool>
{
    public string RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public class AssignPermissionToRoleCommandHandler(
    IGradeXDbContext context,
    RoleManager<ApplicationRole> roleManager)
    : IRequestHandler<AssignPermissionToRoleCommand, bool>
{
    public async Task<bool> Handle(AssignPermissionToRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.RoleId);
        if (role == null) throw new Exception("Role not found");

        var permission = await context.Permissions.FindAsync(request.PermissionId);
        if (permission == null) throw new Exception("Permission not found");

        var rolePermission = new RolePermission
        {
            RoleId = request.RoleId,
            PermissionId = request.PermissionId
        };

        context.RolePermissions.Add(rolePermission);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}