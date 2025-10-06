using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GradeX.Application.Features.UserManagement.Permission.Queries;
using GradeX.Application.Features.UserManagement.UserRoles.Commands;
using GradeX.Application.Features.UserManagement.Users.Commands.CreateUser;
using GradeX.Application.Features.UserManagement.Users.Queries;
using GradeX.Domain.Constants;
using GradeX.Application.Features.UserManagement.Users.Commands.UpdateUser;
using GradeX.Application.Common.Interfaces;
using GradeX.Application.Features.UserManagement.Users.Commands.DeleteUser;

namespace GradeX.Api.Controllers;
[Route("api/users")]
[ApiController]
[Authorize(AuthenticationSchemes = "Bearer")]
public class UsersController : BaseController
{

    [HasPermission(PermissionConstants.User.View)]
    [HttpGet("getAllUsers")]
    public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUsersQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

  [HasPermission(PermissionConstants.User.Create)]
    [HttpPost("create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {
       
        return Ok(new {id =await Mediator.Send(command) });
    }
     [HasPermission(PermissionConstants.User.Create)]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
    [HasPermission(PermissionConstants.User.Delete)]
    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteUser([FromBody] DeleteUserCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.AssignRole)]
    [HttpPost("assignRole")]
    public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleToUserCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.View)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        return Ok(await Mediator.Send(new GetUserByIdQuery { UserId = id }));
    }

    [Authorize]
    [HttpGet("currentUserPermissions/{sub}")]
    public async Task<IActionResult> GetCurrentUserPermissions(string sub)
    {
        var auth0Id = sub;

        if (string.IsNullOrEmpty(auth0Id))
        {
            return Unauthorized("Auth0 ID is missing in the token.");
        }

        var permissions = await Mediator.Send(new GetUserPermissionsQuery { Auth0Id = auth0Id });
        return Ok(permissions);
    }

    
}
