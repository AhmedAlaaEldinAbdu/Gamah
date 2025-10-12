using GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;
using GradeX.Application.Features.UserManagement.Permission.Commands.DeletePermission;
using GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;
using GradeX.Application.Features.UserManagement.Permission.Queries;
using GradeX.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Api.Controllers;

[Route("api/permissions")]
[ApiController]
[Authorize(AuthenticationSchemes = "Bearer")]
public class PermissionsController : BaseController
{
    [HasPermission(PermissionConstants.PermissionTable.View)]
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllPermissions([FromQuery] GetAllPermissionsQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HasPermission(PermissionConstants.PermissionTable.Create)]
    [HttpPost("create")]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HasPermission(PermissionConstants.PermissionTable.Edit)]
    [HttpPut("update")]
    public async Task<IActionResult> UpdatePermission( [FromBody] UpdatePermissionCommand command)
    {
        return Ok(await _mediator.Send(command));
    }
    [HasPermission(PermissionConstants.PermissionTable.Delete)]
    [HttpDelete("Delete")]
    public async Task<IActionResult> DeletePermission(Guid id)
    {
        return Ok(await _mediator.Send(new DeletePermissionCommand { Id =id}));
    }

    [HasPermission(PermissionConstants.PermissionTable.View)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPermissionById(Guid id)
    {
        return Ok(await _mediator.Send(new GetPermissionByIdQuery { Id = id }));
    }
}
