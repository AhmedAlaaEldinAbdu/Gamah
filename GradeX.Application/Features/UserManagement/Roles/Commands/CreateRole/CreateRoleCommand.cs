using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.CreateRole;


public class CreateRoleCommand : IRequest<bool>
{
    public string RoleName { get; set; }
    public string Description { get; set; }
    public List<string> Permissions { get; set; } // Ensure Permissions are stored as Guid IDs
}

public class CreateRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context)
    : IRequestHandler<CreateRoleCommand, bool>
{
    public async Task<bool> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        // Check if role already exists
        var existingRole = await roleManager.FindByNameAsync(request.RoleName);
        if (existingRole != null)
            throw new RegaValidationException($"Role '{request.RoleName}' already exists.");

        // Create new role
        var role = new ApplicationRole
        {
            Name = request.RoleName,
            Description = request.Description
        };

        var roleResult = await roleManager.CreateAsync(role);
        if (!roleResult.Succeeded)
            throw new RegaValidationException($"Failed to create role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");

        // Assign permissions to the role
        if (request.Permissions != null && request.Permissions.Any())
        {
            var permissions = await context.Permissions
                .Where(p => request.Permissions.Contains(p.Id.ToString()))
                .ToListAsync(cancellationToken);

            if (permissions.Count != request.Permissions.Count)
                throw new RegaValidationException("One or more permissions were not found.");

            var rolePermissions = permissions.Select(permission => new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permission.Id
            }).ToList();

            await context.RolePermissions.AddRangeAsync(rolePermissions, cancellationToken);
        }

        // Save changes
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}