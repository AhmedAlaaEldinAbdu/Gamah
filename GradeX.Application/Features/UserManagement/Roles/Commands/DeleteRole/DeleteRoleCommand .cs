using Ardalis.Result;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.DeleteRole;
public class DeleteRoleCommand : IRequest<Result<string>>
{
    public string RoleId { get; set; }
}
public class DeleteRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context) : IRequestHandler<DeleteRoleCommand, Result<string>>
{

    public async Task<Result<string>>Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Find the role with related UserRoles and RolePermissions
        var role = await roleManager.Roles
            .Include(r => r.UserRoles)         // Ensure we check assigned users
            .Include(r => r.RolePermissions)  // Ensure we fetch related permissions
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
            Result.Error ($"Role with ID '{request.RoleId}' not found.");

        // 🔹 Prevent deletion if the role is assigned to users
        if (role.UserRoles.Any())
            Result.Error("Cannot delete a role that has assigned users.");

        // 🔹 Delete related permissions
        context.RolePermissions.RemoveRange(role.RolePermissions);
        await context.SaveChangesAsync(cancellationToken);

        // 🔹 Delete the role
        var result = await roleManager.DeleteAsync(role);
        if (!result.Succeeded)
            Result.Error($"Failed to delete role: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        return Result.Success(request.RoleId);
    }
}