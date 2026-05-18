using GradeX.Application.Features.UserManagement.RolePermissions.Commands;
using GradeX.Application.Features.UserManagement.RolePermissions.Queries;
using GradeX.Application.Features.UserManagement.Roles.Commands.CreateRole;
using GradeX.Application.Features.UserManagement.Roles.Commands.DeleteRole;
using GradeX.Application.Features.UserManagement.Roles.Commands.UpdateRole;
using GradeX.Application.Features.UserManagement.Roles.Queries;
using GradeX.Domain.Constants;

namespace GradeX.Api.Controllers;

[Route("api/roles")]
[ApiController]
[Authorize(AuthenticationSchemes = "Bearer")]
public class RolesController : BaseController
{
    [HasPermission(PermissionConstants.Role.View)]
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllRoles()
    {
        return Ok(await _mediator.Send(new GetAllRolesQuery()));
    }
    [HttpGet("getAllList")]
    [HasPermission(PermissionConstants.Role.View)]
    public async Task<IActionResult> GetAllRolesList([FromQuery] GetAllRolesListQuery command)
    {
        return Ok(await _mediator.Send(command));
    }
    [HasPermission(PermissionConstants.Role.Create)]
    [HttpPost("create")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.Role.Edit)]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateRole([FromBody] UpdateRoleCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.Role.Delete)]
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteRole(string id)
    {
        return Ok(await _mediator.Send(new DeleteRoleCommand { RoleId = id }));
    }

    [HasPermission(PermissionConstants.Role.AssignPermission)]
    [HttpPost("assignPermission")]
    public async Task<IActionResult> AssignPermissionToRole([FromBody] AssignPermissionToRoleCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.Role.AssignPermission)]
    [HttpPost("assignSchoolPermission")]
    public async Task<IActionResult> AssignPermissionToSchoolRole([FromBody] AssignPermissionToSchoolRoleCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.Role.RemovePermission)]
    [HttpDelete("removePermission")]
    public async Task<IActionResult> RemovePermissionFromRole([FromBody] RemovePermissionFromRoleCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.Role.View)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoleById(string id)
    {
        return Ok(await _mediator.Send(new GetRoleByIdQuery { RoleId = id }));
    }

    [HasPermission(PermissionConstants.Role.View)]
    [HttpGet("GetRolePermissions")]
    public async Task<IActionResult> GetRolePermissions([FromQuery] GetRolePermissionsQuery query)
    {
        return Ok(await _mediator.Send(query));
    }
}
