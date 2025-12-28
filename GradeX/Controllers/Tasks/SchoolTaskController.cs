
using GradeX.Api.Controllers;
using GradeX.Application.Features.SchoolTasks.Commands.Create;
using GradeX.Application.Features.SchoolTasks.Commands.Delete;
using GradeX.Application.Features.SchoolTasks.Commands.Update;
using GradeX.Application.Features.SchoolTasks.Queries.GetAll;
using GradeX.Application.Features.SchoolTasks.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class SchoolTaskController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllSchoolTasksQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetTaskStatusbyId")]
    public async Task<IActionResult> GetTaskStatusbyId([FromQuery] GetTaskStatusbyIdQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetAllTaskByStudentId")]
    public async Task<IActionResult> GetAllTaskByStudentId([FromQuery] GetAllTaskByStudentIdQuery Query)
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
        var result = await _mediator.Send(new GetSchoolTaskByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateSchoolTaskCommand command)
    {
        var result = await _mediator.Send(command );
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateSchoolTaskCommand Command)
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
        var result = await _mediator.Send(new DeleteSchoolTaskCommand { Id = id });
        return Ok(result);
    }
}

