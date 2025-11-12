
using GradeX.Api.Controllers;
using GradeX.Application.Features.Books.Commands.Create;
using GradeX.Application.Features.Books.Commands.Delete;
using GradeX.Application.Features.Books.Commands.Update;
using GradeX.Application.Features.Books.Queries.GetAll;
using GradeX.Application.Features.Books.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class BookController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllBooksQuery Query)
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
        var result = await _mediator.Send(new GetBookByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto Dto)
    {
        var result = await _mediator.Send(new CreateBookCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateBookDto Dto)
    {
        var result = await _mediator.Send(new UpdateBookCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteBookCommand { Id = id });
        return Ok(result);
    }
}

