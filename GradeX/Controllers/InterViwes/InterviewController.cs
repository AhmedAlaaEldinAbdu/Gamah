
using GradeX.Api.Controllers;
using GradeX.Application.Features.Interviews.Commands.Create;
using GradeX.Application.Features.Interviews.Commands.Delete;
using GradeX.Application.Features.Interviews.Commands.Update;
using GradeX.Application.Features.Interviews.Queries.GetAll;
using GradeX.Application.Features.Interviews.Queries.GetById;
using GradeX.Application.Features.RequestAppointments.Commands.ConfirmAppointment;
using Microsoft.AspNetCore.Mvc;


public class InterviewController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllInterviewsQuery Query)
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
        var result = await _mediator.Send(new GetInterviewByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInterviewDto Dto)
    {
        var result = await _mediator.Send(new CreateInterviewCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateInterviewDto Dto)
    {
        var result = await _mediator.Send(new UpdateInterviewCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }
    [HttpPut("ConfirmAppointment")]
    public async Task<IActionResult> ConfirmAppointment(ConfirmAppointmentQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteInterviewCommand { Id = id });
        return Ok(result);
    }
}

