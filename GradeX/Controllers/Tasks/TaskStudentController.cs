
using GradeX.Api.Controllers;
using GradeX.Application.Features.SchoolTask.Queries.GetByStudentId;
using GradeX.Application.Features.TaskStudents.Commands.Delete;
using GradeX.Application.Features.TaskStudents.Commands.Update;
using GradeX.Application.Features.TaskStudents.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class TaskStudentController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>


    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTaskStudentByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("GetMaterialTasksByStudentId/{studentId:guid}")]
    public async Task<IActionResult> Get(Guid studentId , [FromQuery] DateTime taskDate , [FromQuery] string lang = "ar")
    {
        var result = await _mediator.Send(new GetMaterialTasksByStudentIdQuery (new GetMaterialTasksByStudentIdRequest { Language = lang , StudentId = studentId , TaskDate = taskDate }));
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>


    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateTaskStudentCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTaskStudentCommand { Id = id });
        return Ok(result);
    }
}

