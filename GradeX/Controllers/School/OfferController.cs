
using GradeX.Api.Controllers;
using GradeX.Application.Features.Offers.Commands.Create;
using GradeX.Application.Features.Offers.Commands.Delete;
using GradeX.Application.Features.Offers.Commands.Update;
using GradeX.Application.Features.Offers.Queries.GetAll;
using GradeX.Application.Features.Offers.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class OfferController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllOffersQuery Query)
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
        var result = await _mediator.Send(new GetOfferByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOfferDto Dto)
    {
        var result = await _mediator.Send(new CreateOfferCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateOfferDto Dto)
    {
        var result = await _mediator.Send(new UpdateOfferCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteOfferCommand { Id = id });
        return Ok(result);
    }
}

