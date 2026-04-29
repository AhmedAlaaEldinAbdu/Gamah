
using GradeX.Api.Controllers;
using GradeX.Application.Features.TaskCorrections.Commands.Create;
using GradeX.Application.Features.TaskCorrections.Commands.Delete;
using GradeX.Application.Features.TaskCorrections.Commands.Update;
using GradeX.Application.Features.TaskCorrections.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class TaskCorrectionTeacherController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>


    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{TaskStudentId:guid}")]
    public async Task<IActionResult> GetById(Guid TaskStudentId)
    {
        var result = await _mediator.Send(new GetTaskCorrectionByIdTeacherQuery { TaskStudentId = TaskStudentId });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateTaskCorrectionTeacherCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateTaskCorrectionTeacherCommand Command)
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
        var result = await _mediator.Send(new DeleteTaskCorrectionTeacherCommand { Id = id });
        return Ok(result);
    }
}

