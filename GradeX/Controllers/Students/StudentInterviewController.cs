
using GradeX.Api.Controllers;
using GradeX.Application.Features.StudentInterviews.Commands.Create;
using GradeX.Application.Features.StudentInterviews.Commands.Delete;
using GradeX.Application.Features.StudentInterviews.Commands.Update;
using GradeX.Application.Features.StudentInterviews.Queries.GetAll;
using GradeX.Application.Features.StudentInterviews.Queries.GetById;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmInterview;
using Microsoft.AspNetCore.Mvc;


public class StudentInterviewController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllStudentInterviewsQuery Query)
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
        var result = await _mediator.Send(new GetStudentInterviewByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentInterviewDto Dto)
    {
        var result = await _mediator.Send(new CreateStudentInterviewCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateStudentInterviewDto Dto)
    {
        var result = await _mediator.Send(new UpdateStudentInterviewCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    [HttpPut("ConfirmInterviews")]
    public async Task<IActionResult> ConfirmInterview(ConfirmInterviewCommand command)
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
        var result = await _mediator.Send(new DeleteStudentInterviewCommand { Id = id });
        return Ok(result);
    }
}

