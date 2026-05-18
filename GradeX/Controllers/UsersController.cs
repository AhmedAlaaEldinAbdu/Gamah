using GradeX.Application.Features.UserManagement.Permission.Queries;
using GradeX.Application.Features.UserManagement.UserRoles.Commands;
using GradeX.Application.Features.UserManagement.Users.Commands.CreateUser;
using GradeX.Application.Features.UserManagement.Users.Commands.DeleteUser;
using GradeX.Application.Features.UserManagement.Users.Commands.UpdateUser;
using GradeX.Application.Features.UserManagement.Users.Queries;
using GradeX.Domain.Constants;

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
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.Create)]
    [HttpPost("create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {

        return Ok(new { id = await _mediator.Send(command) });
    }
    [HasPermission(PermissionConstants.User.Create)]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }
    [HasPermission(PermissionConstants.User.Delete)]
    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteUser([FromBody] DeleteUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.AssignRole)]
    [HttpPost("assignRole")]
    public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleToUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.AssignRole)]
    [HttpPost("assignSchoolRole")]
    public async Task<IActionResult> AssignRoleToSchoolUser([FromBody] AssignRoleToSchoolUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.AssignRole)]
    [HttpDelete("UnassignRole")]
    public async Task<IActionResult> UnassignRoleToUser([FromBody] UnassignRoleFromUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.User.View)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        return Ok(await _mediator.Send(new GetUserByIdQuery { UserId = id }));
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

        var permissions = await _mediator.Send(new GetUserPermissionsQuery { Auth0Id = auth0Id });
        return Ok(permissions);
    }


}
