
using GradeX.Api.Controllers;
using GradeX.Application.Features.DailyReports.Commands.Create;
using GradeX.Application.Features.DailyReports.Commands.Delete;
using GradeX.Application.Features.DailyReports.Commands.Update;
using GradeX.Application.Features.DailyReports.Queries.GetAll;
using GradeX.Application.Features.DailyReports.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class DailyReportController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllDailyReportsQuery Query)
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
        var result = await _mediator.Send(new GetDailyReportByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDailyReportCommand command)
    {
        var result = await _mediator.Send(command );
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(UpdateDailyReportCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteDailyReportCommand { Id = id });
        return Ok(result);
    }
}

