
using GradeX.Api.Controllers;
using GradeX.Application.Features.TeacherNotes.Commands.Create;
using GradeX.Application.Features.TeacherNotes.Commands.Delete;
using GradeX.Application.Features.TeacherNotes.Commands.Update;
using GradeX.Application.Features.TeacherNotes.Queries.GetAll;
using GradeX.Application.Features.TeacherNotes.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class TeacherNoteController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTeacherNotesQuery Query)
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
        var result = await _mediator.Send(new GetTeacherNoteByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateTeacherNoteCommand Dto)
    {
        var result = await _mediator.Send(Dto );
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    //[HttpPut]
    //public async Task<IActionResult> Update(Guid Id, [FromBody] CreateTeacherNoteDto Dto)
    //{
    //    var result = await _mediator.Send(new UpdateTeacherNoteCommand { Id = Id, Dto = Dto });
    //    return Ok(result);
    //}

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTeacherNoteCommand { Id = id });
        return Ok(result);
    }
}

