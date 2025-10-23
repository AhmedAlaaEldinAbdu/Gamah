
using GradeX.Api.Controllers;
using GradeX.Application.Features.Regions.Commands.Create;
using GradeX.Application.Features.Regions.Commands.Delete;
using GradeX.Application.Features.Regions.Commands.Update;
using GradeX.Application.Features.Regions.Queries.GetAll;
using GradeX.Application.Features.Regions.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class RegionController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllRegionsQuery Query)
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
        var result = await _mediator.Send(new GetRegionByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegionDto Dto)
    {
        var result = await _mediator.Send(new CreateRegionCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateRegionDto Dto)
    {
        var result = await _mediator.Send(new UpdateRegionCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteRegionCommand { Id = id });
        return Ok(result);
    }
}

