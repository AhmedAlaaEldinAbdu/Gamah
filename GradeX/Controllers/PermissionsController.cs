using GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;
using GradeX.Application.Features.UserManagement.Permission.Commands.DeletePermission;
using GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;
using GradeX.Application.Features.UserManagement.Permission.Queries;

namespace GradeX.Api.Controllers;

[Route("api/permissions")]
[ApiController]
[Authorize(AuthenticationSchemes = "Bearer")]
public class PermissionsController : BaseController
{
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllPermissions([FromQuery] GetAllPermissionsQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdatePermission( [FromBody] UpdatePermissionCommand command)
    {
        return Ok(await _mediator.Send(command));
    }
    [HttpDelete("Delete")]
    public async Task<IActionResult> DeletePermission(Guid id)
    {
        return Ok(await _mediator.Send(new DeletePermissionCommand { Id =id}));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPermissionById(Guid id)
    {
        return Ok(await _mediator.Send(new GetPermissionByIdQuery { Id = id }));
    }
}
