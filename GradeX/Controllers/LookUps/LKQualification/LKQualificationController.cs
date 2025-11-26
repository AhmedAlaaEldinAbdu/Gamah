
using GradeX.Api.Controllers;
using GradeX.Application.Features.LKQualifications.Commands.Create;
using GradeX.Application.Features.LKQualifications.Commands.Delete;
using GradeX.Application.Features.LKQualifications.Commands.Update;
using GradeX.Application.Features.LKQualifications.Queries.GetAll;
using GradeX.Application.Features.LKQualifications.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class LKQualificationController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLKQualificationsQuery Query)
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
        var result = await _mediator.Send(new GetLKQualificationByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLKQualificationDto Dto)
    {
        var result = await _mediator.Send(new CreateLKQualificationCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKQualificationDto Dto)
    {
        var result = await _mediator.Send(new UpdateLKQualificationCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLKQualificationCommand { Id = id });
        return Ok(result);
    }
}

