
using GradeX.Api.Controllers;
using GradeX.Application.Features.LKAdministrativePositions.Commands.Create;
using GradeX.Application.Features.LKAdministrativePositions.Commands.Delete;
using GradeX.Application.Features.LKAdministrativePositions.Commands.Update;
using GradeX.Application.Features.LKAdministrativePositions.Queries.GetAll;
using GradeX.Application.Features.LKAdministrativePositions.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class LKAdministrativePositionController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLKAdministrativePositionsQuery Query)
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
        var result = await _mediator.Send(new GetLKAdministrativePositionByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLKAdministrativePositionDto Dto)
    {
        var result = await _mediator.Send(new CreateLKAdministrativePositionCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKAdministrativePositionDto Dto)
    {
        var result = await _mediator.Send(new UpdateLKAdministrativePositionCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLKAdministrativePositionCommand { Id = id });
        return Ok(result);
    }
}

