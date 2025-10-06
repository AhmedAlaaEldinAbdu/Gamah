using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Features.UserManagement.Users.Commands.UpdateUser;


public class UpdateUserCommand : IRequest<bool>
{
    public string UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string RoleId { get; set; }
    public string PhoneNumber { get; set; }

}

public class UpdateUserCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    : IRequestHandler<UpdateUserCommand, bool>
{
    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Find user by ID
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user == null)
            throw new NotFoundException("User not found");

        // Update user details
        user.FullName = request.FullName;
        user.Email = request.Email;
        user.UserName = request.Email;
        user.PhoneNumber = request.PhoneNumber;
        

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            throw new Exception($"Failed to update user: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");

        // Find the new role
        var role = await roleManager.FindByIdAsync(request.RoleId);
        if (role == null)
            throw new RegaValidationException("Role not found");

        // Get current roles
        var currentRoles = await userManager.GetRolesAsync(user);

        // Remove from old roles
        if (currentRoles.Any())
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                throw new Exception($"Failed to remove user from old roles: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
        }

        // Assign new role
        var addRoleResult = await userManager.AddToRoleAsync(user, role.Name);
        if (!addRoleResult.Succeeded)
            throw new Exception($"Failed to assign new role: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");

        return true;
    }
}