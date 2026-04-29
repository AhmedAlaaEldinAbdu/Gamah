
using GradeX.Api.Controllers;
using GradeX.Application.Features.SchoolTasks.Commands.Create;
using GradeX.Application.Features.SchoolTasks.Commands.Delete;
using GradeX.Application.Features.SchoolTasks.Commands.Update;
using GradeX.Application.Features.SchoolTasks.Queries.GetAll;
using GradeX.Application.Features.SchoolTasks.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class SchoolTaskTeacherController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllSchoolTasksTeacherQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetTaskStatusbyId")]
    public async Task<IActionResult> GetTaskStatusbyId([FromQuery] GetTaskStatusbyIdTeacherQuery Query)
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
        var result = await _mediator.Send(new GetSchoolTaskByIdTeacherQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateSchoolTaskTeacherCommand command)
    {
        var result = await _mediator.Send(command );
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateSchoolTaskTeacherCommand Command)
    {
        var result = await _mediator.Send(Command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteSchoolTaskTeacherCommand { Id = id });
        return Ok(result);
    }
}

