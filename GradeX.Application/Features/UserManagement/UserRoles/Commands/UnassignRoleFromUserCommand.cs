using Ardalis.Result;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.UserRoles.Commands
{
    public class UnassignRoleFromUserCommand : IRequest<Result<UnassignRoleFromUserCommand>>
    {
        public string UserId { get; set; }
        public string RoleId { get; set; }
    }

    public class UnassignRoleFromUserCommandHandler : IRequestHandler<UnassignRoleFromUserCommand, Result<UnassignRoleFromUserCommand>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public UnassignRoleFromUserCommandHandler(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<Result<UnassignRoleFromUserCommand>> Handle(UnassignRoleFromUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                Result.Error("USER_NOT_FOUND");

            var role = await _roleManager.FindByIdAsync(request.RoleId);
            if (role == null)
                Result.Error("ROLE_NOT_FOUND");

            if (!await _userManager.IsInRoleAsync(user, role.Name))
                Result.Error("USER_NOT_ASSIGNED_TO_ROLE");

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);

            if (!result.Succeeded)
                Result.Error("FAILED_TO_REMOVE_ROLE");

            return Result.Success(request, "ROLE_REMOVED_SUCCESSFULLY");
        }
    }
}

