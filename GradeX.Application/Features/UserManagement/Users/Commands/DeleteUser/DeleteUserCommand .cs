using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Features.UserManagement.Users.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<bool>
{
    public string UserId { get; set; }
}

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DeleteUserCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) throw new RegaValidationException("User not found");

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}