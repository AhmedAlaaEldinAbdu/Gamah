using System.Data;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Exceptions;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Ardalis.Result;

namespace GradeX.Application.Features.UserManagement.Users.Queries;

public class GetUserByIdQuery : IRequest<Result< ApplicationUserDto>>
{
    public string UserId { get; set; }
}

public class GetUserByIdQueryHandler (UserManager<ApplicationUser> userManager,IMapper mapper ) : IRequestHandler<GetUserByIdQuery,Result< ApplicationUserDto>>
{
 

 
    public async Task<Result<ApplicationUserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.Users
            .Include(x => x.UserRoles)
            .ThenInclude(ur => ur.Role) // Ensure Role is loaded
            .FirstOrDefaultAsync(x => x.Id == request.UserId);

        if (user == null) Result.Error ("User not found");
        var userDto = mapper.Map<ApplicationUserDto>(user);
        userDto.Roles = user.UserRoles.Select(x => x.RoleId).ToList();
        return Result.Success(userDto);
    }
}