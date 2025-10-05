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
    public async Task<IActionResult> GetAllPermissions()
    {
        return Ok(await Mediator.Send(new GetAllPermissionsQuery()));
    }

    //[HasPermission(PermissionConstants.PermissionTable.Create)]
    //[HttpPost("create")]
    //public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionCommand command)
    //{
    //    return Ok(await Mediator.Send(command));
    //}

    //[HasPermission(PermissionConstants.PermissionTable.Edit)]
    //[HttpPut("update/{id}")]
    //public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] UpdatePermissionCommand command)
    //{
    //    command.Id = id;
    //    return Ok(await Mediator.Send(command));
    //}

    [HasPermission(PermissionConstants.PermissionTable.View)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPermissionById(int id)
    {
        return Ok(await Mediator.Send(new GetPermissionByIdQuery { Id = id }));
    }
}
