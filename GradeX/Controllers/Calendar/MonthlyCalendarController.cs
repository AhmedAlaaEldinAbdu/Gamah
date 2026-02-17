
using GradeX.Api.Controllers;
using GradeX.Application.Features.MonthlyCalendars.Commands.Create;
using GradeX.Application.Features.MonthlyCalendars.Commands.Delete;
using GradeX.Application.Features.MonthlyCalendars.Commands.Update;
using GradeX.Application.Features.MonthlyCalendars.Queries.GetAll;
using GradeX.Application.Features.MonthlyCalendars.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class MonthlyCalendarController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllMonthlyCalendarsQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetAllMobile")]
    public async Task<IActionResult> GetAllMobile([FromQuery] GetAllMonthlyCalendarsMoblieQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetAllTeacher")]
    public async Task<IActionResult> GetAllTeacher([FromQuery] GetAllMonthlyCalendarsTeacherQuery Query)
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
        var result = await _mediator.Send(new GetMonthlyCalendarByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMonthlyCalendarDto Dto)
    {
        var result = await _mediator.Send(new CreateMonthlyCalendarCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateMonthlyCalendarDto Dto)
    {
        var result = await _mediator.Send(new UpdateMonthlyCalendarCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteMonthlyCalendarCommand { Id = id });
        return Ok(result);
    }
}

