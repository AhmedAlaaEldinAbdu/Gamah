
using GradeX.Api.Controllers;
using GradeX.Application.Features.LKPaymentMethods.Commands.Create;
using GradeX.Application.Features.LKPaymentMethods.Commands.Delete;
using GradeX.Application.Features.LKPaymentMethods.Commands.Update;
using GradeX.Application.Features.LKPaymentMethods.Queries.GetAll;
using GradeX.Application.Features.LKPaymentMethods.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class LKPaymentMethodController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLKPaymentMethodsQuery Query)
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
        var result = await _mediator.Send(new GetLKPaymentMethodByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLKPaymentMethodDto Dto)
    {
        var result = await _mediator.Send(new CreateLKPaymentMethodCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKPaymentMethodDto Dto)
    {
        var result = await _mediator.Send(new UpdateLKPaymentMethodCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLKPaymentMethodCommand { Id = id });
        return Ok(result);
    }
}

