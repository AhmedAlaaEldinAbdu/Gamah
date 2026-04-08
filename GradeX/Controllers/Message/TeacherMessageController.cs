
using GradeX.Api.Controllers;
using GradeX.Application.Features.TeacherMessages.Commands.Create;
using GradeX.Application.Features.TeacherMessages.Commands.Delete;
using GradeX.Application.Features.TeacherMessages.Commands.Update;
using GradeX.Application.Features.TeacherMessages.Queries.GetAll;
using GradeX.Application.Features.TeacherMessages.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class TeacherMessageController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTeacherMessagesQuery Query)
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
        var result = await _mediator.Send(new GetTeacherMessageByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateTeacherMessageCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    //[HttpPut]
    //public async Task<IActionResult> Update(Guid Id, [FromBody] CreateTeacherMessageDto Dto)
    //{
    //    var result = await _mediator.Send(new UpdateTeacherMessageCommand { Id = Id, Dto = Dto });
    //    return Ok(result);
    //}

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTeacherMessageCommand { Id = id });
        return Ok(result);
    }
}

