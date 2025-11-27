
using GradeX.Api.Controllers;
using GradeX.Application.Features.TeacherAssignments.Commands.Create;
using GradeX.Application.Features.TeacherAssignments.Commands.Delete;
using GradeX.Application.Features.TeacherAssignments.Commands.Update;
using GradeX.Application.Features.TeacherAssignments.Queries.GetAll;
using GradeX.Application.Features.TeacherAssignments.Queries.GetById;
using GradeX.Application.Features.Teachers.TeacherAssignment.Queries.GetAllTeacherClass;
using Microsoft.AspNetCore.Mvc;


public class TeacherAssignmentController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTeacherAssignmentsQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }

    [HttpGet("GetAllTeacherClass")]
    public async Task<IActionResult> GetAllTeacherClass([FromQuery] GetAllTeacherClassQuery Query)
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
        var result = await _mediator.Send(new GetTeacherAssignmentByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeacherAssignmentDto Dto)
    {
        var result = await _mediator.Send(new CreateTeacherAssignmentCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateTeacherAssignmentDto Dto)
    {
        var result = await _mediator.Send(new UpdateTeacherAssignmentCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTeacherAssignmentCommand { Id = id });
        return Ok(result);
    }
}

