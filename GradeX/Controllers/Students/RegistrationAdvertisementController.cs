
using GradeX.Api.Controllers;
using GradeX.Application.Features.RegistrationAdvertisements.Commands.Create;
using GradeX.Application.Features.RegistrationAdvertisements.Commands.Delete;
using GradeX.Application.Features.RegistrationAdvertisements.Commands.Update;
using GradeX.Application.Features.RegistrationAdvertisements.Queries.GetAll;
using GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class RegistrationAdvertisementController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllRegistrationAdvertisementsQuery Query)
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
        var result = await _mediator.Send(new GetRegistrationAdvertisementByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegistrationAdvertisementDto Dto)
    {
        var result = await _mediator.Send(new CreateRegistrationAdvertisementCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateRegistrationAdvertisementDto Dto)
    {
        var result = await _mediator.Send(new UpdateRegistrationAdvertisementCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteRegistrationAdvertisementCommand { Id = id });
        return Ok(result);
    }
}

