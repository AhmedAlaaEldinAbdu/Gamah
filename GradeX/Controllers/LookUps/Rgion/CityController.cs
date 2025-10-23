
using GradeX.Api.Controllers;
using GradeX.Application.Features.Citys.Commands.Create;
using GradeX.Application.Features.Citys.Commands.Delete;
using GradeX.Application.Features.Citys.Commands.Update;
using GradeX.Application.Features.Citys.Queries.GetAll;
using GradeX.Application.Features.Citys.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class CityController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCitysQuery Query)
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
        var result = await _mediator.Send(new GetCityByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCityDto Dto)
    {
        var result = await _mediator.Send(new CreateCityCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateCityDto Dto)
    {
        var result = await _mediator.Send(new UpdateCityCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteCityCommand { Id = id });
        return Ok(result);
    }
}

