using Ardalis.Result;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.UserRoles.Commands;

public class AssignRoleToUserCommand : IRequest<Result<AssignRoleToUserCommand>>
{
    public string UserId { get; set; }
    public string RoleId { get; set; }
}

public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, Result<AssignRoleToUserCommand>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public AssignRoleToUserCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<Result<AssignRoleToUserCommand>> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) Result.Error("USER_NOT_FOUNT");

        var role = await _roleManager.FindByIdAsync(request.RoleId);
        if (role == null) Result.Error("ROLE_NOT_FOUND");

        var result = await _userManager.AddToRoleAsync(user, role.Name);
        return Result.Success(request,"ROLE_ASSIGNED_SUCCESSFULLY");
    }
}