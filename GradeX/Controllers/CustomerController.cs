
using GradeX.Api.Controllers;
using GradeX.Application.Features.Customers.Commands.Create;
using GradeX.Application.Features.Customers.Commands.Delete;
using GradeX.Application.Features.Customers.Commands.Update;
using GradeX.Application.Features.Customers.Queries.GetAll;
using GradeX.Application.Features.Customers.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class CustomerController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCustomersQuery Query)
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
        var result = await _mediator.Send(new GetCustomerByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto Dto)
    {
        var result = await _mediator.Send(new CreateCustomerCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateCustomerDto Dto)
    {
        var result = await _mediator.Send(new UpdateCustomerCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteCustomerCommand { Id = id });
        return Ok(result);
    }
}

