using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Application.Common.Constants;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateUser;

public class CreateUserCommand : IRequest<string>
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string RoleId { get; set; }
    public string PhoneNumber { get; set; }
}
public class CreateUserCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager) : IRequestHandler<CreateUserCommand, string>
{
    public async Task<string> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            PhoneNumber=request.PhoneNumber,
            EmailConfirmed = true,
            PhoneNumberConfirmed = true,


        };
        var userResult = await userManager.CreateAsync(user, AppConstant.DefaultPassword);
        var role = await roleManager.FindByIdAsync(request.RoleId);
        if (role == null) throw new RegaValidationException("Role not found");

        var roleResult = await userManager.AddToRoleAsync(user, role.Name);
        if (!userResult.Succeeded)
            throw new Exception($"Failed to create user: {string.Join(", ", userResult.Errors.Select(e => e.Description))}");
        if (!roleResult.Succeeded)
            throw new Exception($"Failed to Add To Role : {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");

        return user.Id;
    }
}