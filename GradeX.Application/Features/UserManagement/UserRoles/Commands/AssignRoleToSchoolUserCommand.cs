using Ardalis.Result;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.UserRoles.Commands;

public class AssignRoleToSchoolUserCommand : IRequest<Result<AssignRoleToSchoolUserCommand>>
{
    public string UserId { get; set; }
    public List<string> RoleIds { get; set; }
}

public class AssignRoleToSchoolUserCommandHandler(
    UserManager<ApplicationUser> _userManager,
    RoleManager<ApplicationRole> _roleManager,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<AssignRoleToSchoolUserCommand, Result<AssignRoleToSchoolUserCommand>>
{
    public async Task<Result<AssignRoleToSchoolUserCommand>> Handle(AssignRoleToSchoolUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) return Result.Error(_localizer["USER_NOT_FOUND"]);

        foreach (var roleId in request.RoleIds)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null) return Result.Error(_localizer["ROLE_NOT_FOUND"]);

            var result = await _userManager.AddToRoleAsync(user, role.Name);
            if (!result.Succeeded)
                return Result.Error(_localizer["FAILED_TO_ASSIGN_ROLE"]);
        }

        return Result.Success(request, _localizer["ROLES_ASSIGNED_SUCCESSFULLY"]);
    }
}