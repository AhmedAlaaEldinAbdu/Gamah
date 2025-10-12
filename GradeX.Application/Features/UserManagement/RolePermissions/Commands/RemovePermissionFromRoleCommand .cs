using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Commands;

public class RemovePermissionFromRoleCommand : IRequest<Result<RemovePermissionFromRoleCommand>>
{
    public string RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public class RemovePermissionFromRoleCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RemovePermissionFromRoleCommand, Result<RemovePermissionFromRoleCommand>>
{
 

    public async Task<Result<RemovePermissionFromRoleCommand>> Handle(RemovePermissionFromRoleCommand request, CancellationToken cancellationToken)
    {

        var rolePermission = unitOfWork.Repository<Domain.Entities.UserManagement.RolePermission>()
            .GetAllAsNoTracking(r=>r.PermissionId==request.PermissionId&&r.RoleId==request.RoleId).FirstOrDefault();
        if (rolePermission == null) Result.Error("ROLE_PERMISSION_RELATION_NOT_FOUND");

         await   unitOfWork.Repository<Domain.Entities.UserManagement.RolePermission>().DeleteAsync(rolePermission);
        await unitOfWork.SaveChangesAsync();

        return Result.Success(request, "PERMISSION_REMOVE_SUCCESSFULLY");
    }
}