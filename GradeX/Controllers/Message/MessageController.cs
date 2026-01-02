
using GradeX.Api.Controllers;
using GradeX.Application.Features.Messages.Commands.Create;
using GradeX.Application.Features.Messages.Commands.Delete;
using GradeX.Application.Features.Messages.Commands.Update;
using GradeX.Application.Features.Messages.Queries.GetAll;
using GradeX.Application.Features.Messages.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class MessageController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllMessagesQuery Query)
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
        var result = await _mediator.Send(new GetMessageByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateMessageCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateMessageCommand command)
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
        var result = await _mediator.Send(new DeleteMessageCommand { Id = id });
        return Ok(result);
    }
}

