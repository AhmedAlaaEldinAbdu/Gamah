using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Application.Common.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Ardalis.Result;

namespace GradeX.Application.Features.UserManagement.Users.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<Result<string>>
{
    public string UserId { get; set; }
}

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<string>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DeleteUserCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) Result.Error("User not found");

        var result = await _userManager.DeleteAsync(user);
        return Result.Success(request.UserId,"DELETED_SUCCESSFULLY");
    }
}