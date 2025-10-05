using MediatR;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Commands;

public class RemovePermissionFromRoleCommand : IRequest<bool>
{
    public string RoleId { get; set; }
    public string PermissionId { get; set; }
}

public class RemovePermissionFromRoleCommandHandler(IGradeXDbContext context) : IRequestHandler<RemovePermissionFromRoleCommand, bool>
{
 

    public async Task<bool> Handle(RemovePermissionFromRoleCommand request, CancellationToken cancellationToken)
    {
        var rolePermission = await context.RolePermissions.FindAsync(request.RoleId, request.PermissionId);
        if (rolePermission == null) throw new Exception("Role-Permission relation not found");

        context.RolePermissions.Remove(rolePermission);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}