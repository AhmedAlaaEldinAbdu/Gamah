
using GradeX.Api.Controllers;
using GradeX.Application.Features.Leaves.Commands.Create;
using GradeX.Application.Features.Leaves.Commands.Delete;
using GradeX.Application.Features.Leaves.Commands.Update;
using GradeX.Application.Features.Leaves.Queries.GetAll;
using GradeX.Application.Features.Leaves.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class LeaveController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLeavesQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetLeaveBySchoolBranchId")]
    public async Task<IActionResult> GetLeaveBySchoolBranchId([FromQuery] GetLeaveBySchoolBranchIdQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }

    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetLeaveByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateLeaveDto Dto)
    {
        var result = await _mediator.Send(new CreateLeaveCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromForm] CreateLeaveDto Dto)
    {
        var result = await _mediator.Send(new UpdateLeaveCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLeaveCommand { Id = id });
        return Ok(result);
    }
}

