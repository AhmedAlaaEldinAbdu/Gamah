using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Features.UserManagement.UserRoles.Commands;

public class AssignRoleToUserCommand : IRequest<bool>
{
    public string UserId { get; set; }
    public string RoleId { get; set; }
}

public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, bool>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public AssignRoleToUserCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<bool> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) throw new RegaValidationException("User not found");

        var role = await _roleManager.FindByIdAsync(request.RoleId);
        if (role == null) throw new RegaValidationException("Role not found");

        var result = await _userManager.AddToRoleAsync(user, role.Name);
        return result.Succeeded;
    }
}