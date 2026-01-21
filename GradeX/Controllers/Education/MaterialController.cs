
using GradeX.Api.Controllers;
using GradeX.Application.Features.Materials.Commands.Create;
using GradeX.Application.Features.Materials.Commands.Delete;
using GradeX.Application.Features.Materials.Commands.Update;
using GradeX.Application.Features.Materials.Queries.GetAll;
using GradeX.Application.Features.Materials.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class MaterialController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllMaterialsQuery Query)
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
        var result = await _mediator.Send(new GetMaterialByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMaterialDto Dto)
    {
        var result = await _mediator.Send(new CreateMaterialCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateMaterialDto Dto)
    {
        var result = await _mediator.Send(new UpdateMaterialCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteMaterialCommand { Id = id });
        return Ok(result);
    }
}

