using GradeX.Application.Features.DailyReport.Queries.GetDailyReportByStudentId;
using GradeX.Application.Features.DailyReports.Commands.Create;
using GradeX.Application.Features.DailyReports.Commands.Delete;
using GradeX.Application.Features.DailyReports.Commands.Update;
using GradeX.Application.Features.DailyReports.Queries.GetAll;
using GradeX.Application.Features.DailyReports.Queries.GetById;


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
    [HttpGet("{Id:guid}")]
    public async Task<IActionResult> GetById(Guid Id)
    {
        var result = await _mediator.Send(new GetDailyReportByIdQuery { Id = Id });
        return Ok(result);
    }

    [HttpGet("by-parent")]
    public async Task<IActionResult> GetByStudentId([FromQuery] GetDailyReportByStudentIdQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDailyReportCommand command)
    {
        var result = await _mediator.Send(command);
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
    [HttpDelete("{Id:guid}")]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var result = await _mediator.Send(new DeleteDailyReportCommand { Id = Id });
        return Ok(result);
    }
}

