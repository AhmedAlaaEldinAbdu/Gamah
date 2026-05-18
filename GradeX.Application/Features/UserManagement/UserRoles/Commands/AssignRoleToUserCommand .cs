using Ardalis.Result;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.UserRoles.Commands;

public class AssignRoleToUserCommand : IRequest<Result<AssignRoleToUserCommand>>
{
    public string UserId { get; set; }
    public string RoleId { get; set; }
}

public class AssignRoleToUserCommandHandler(
    UserManager<ApplicationUser> _userManager,
    RoleManager<ApplicationRole> _roleManager,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<AssignRoleToUserCommand, Result<AssignRoleToUserCommand>>
{
    public async Task<Result<AssignRoleToUserCommand>> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) return Result.Error(_localizer["USER_NOT_FOUND"]);

        var role = await _roleManager.FindByIdAsync(request.RoleId);
        if (role == null) return Result.Error(_localizer["ROLE_NOT_FOUND"]);

        var result = await _userManager.AddToRoleAsync(user, role.Name);
        if (!result.Succeeded) return Result.Error(_localizer["FAILED_TO_ASSIGN_ROLE"]);

        return Result.Success(request, _localizer["ROLE_ASSIGNED_SUCCESSFULLY"]);
    }
}