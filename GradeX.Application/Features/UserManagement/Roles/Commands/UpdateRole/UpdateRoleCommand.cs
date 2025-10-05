using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.UpdateRole;


public class UpdateRoleCommand : IRequest<bool>
{
    public string RoleId { get; set; }
    public string RoleName { get; set; }
    public string Description { get; set; }
    public List<string> Permissions { get; set; } = new();
}

public class UpdateRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context) : IRequestHandler<UpdateRoleCommand, bool>
{

    public async Task<bool> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Find the role
        var role = await roleManager.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
            throw new NotFoundException($"Role with ID '{request.RoleId}' not found.");

        // 🔹 Check for duplicate role name (if changed)
        if (!string.Equals(role.Name, request.RoleName, StringComparison.OrdinalIgnoreCase))
        {
            var existingRole = await roleManager.FindByNameAsync(request.RoleName);
            if (existingRole != null)
                throw new NotFoundException($"Role '{request.RoleName}' already exists.");

            role.Name = request.RoleName;
            role.Description = request.Description;
            var updateResult = await roleManager.UpdateAsync(role);
            if (!updateResult.Succeeded)
                throw new Exception($"Failed to update role: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
        }

        // 🔹 Update Role Permissions
        if (request.Permissions.Any())
        {
            var existingPermissions = await context.Permissions
                .Where(p => request.Permissions.Contains(p.Id.ToString()))
                .ToListAsync(cancellationToken);

            if (existingPermissions.Count != request.Permissions.Count)
                throw new NotFoundException("One or more permissions not found.");

            // Remove old permissions
            context.RolePermissions.RemoveRange(role.RolePermissions);

            // Assign new permissions
            var newRolePermissions = existingPermissions.Select(permission => new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permission.Id
            }).ToList();

            context.RolePermissions.AddRange(newRolePermissions);
            await context.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}