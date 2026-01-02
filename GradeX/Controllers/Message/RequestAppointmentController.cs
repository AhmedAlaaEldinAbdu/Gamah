
using GradeX.Api.Controllers;
using GradeX.Application.Features.RequestAppointments.Commands.Create;
using GradeX.Application.Features.RequestAppointments.Commands.Delete;
using GradeX.Application.Features.RequestAppointments.Commands.Update;
using GradeX.Application.Features.RequestAppointments.Queries.GetAll;
using GradeX.Application.Features.RequestAppointments.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class RequestAppointmentController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllRequestAppointmentsQuery Query)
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
        var result = await _mediator.Send(new GetRequestAppointmentByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestAppointmentDto Dto)
    {
        var result = await _mediator.Send(new CreateRequestAppointmentCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateRequestAppointmentDto Dto)
    {
        var result = await _mediator.Send(new UpdateRequestAppointmentCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteRequestAppointmentCommand { Id = id });
        return Ok(result);
    }
}

