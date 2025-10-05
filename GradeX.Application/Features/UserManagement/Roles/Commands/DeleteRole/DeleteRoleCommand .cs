using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.DeleteRole;
public class DeleteRoleCommand : IRequest<bool>
{
    public string RoleId { get; set; }
}
public class DeleteRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context) : IRequestHandler<DeleteRoleCommand, bool>
{

    public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Find the role with related UserRoles and RolePermissions
        var role = await roleManager.Roles
            .Include(r => r.UserRoles)         // Ensure we check assigned users
            .Include(r => r.RolePermissions)  // Ensure we fetch related permissions
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
            throw new RegaValidationException($"Role with ID '{request.RoleId}' not found.");

        // 🔹 Prevent deletion if the role is assigned to users
        if (role.UserRoles.Any())
            throw new RegaValidationException("Cannot delete a role that has assigned users.");

        // 🔹 Delete related permissions
        context.RolePermissions.RemoveRange(role.RolePermissions);
        await context.SaveChangesAsync(cancellationToken);

        // 🔹 Delete the role
        var result = await roleManager.DeleteAsync(role);
        if (!result.Succeeded)
            throw new Exception($"Failed to delete role: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        return true;
    }
}