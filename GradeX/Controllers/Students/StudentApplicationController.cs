
using GradeX.Api.Controllers;
using GradeX.Application.Features.StudentApplication.Commands.UpdateStatus;
using GradeX.Application.Features.StudentApplication.Queries.GetAll;
using GradeX.Application.Features.StudentApplications.Commands.Create;
using GradeX.Application.Features.StudentApplications.Commands.Delete;
using GradeX.Application.Features.StudentApplications.Commands.EditRequest;
using GradeX.Application.Features.StudentApplications.Commands.Update;
using GradeX.Application.Features.StudentApplications.Queries.GetAll;
using GradeX.Application.Features.StudentApplications.Queries.GetMyStudentApplications;
using GradeX.Application.Features.StudentApplications.Queries.GetById;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Mvc;


public class StudentApplicationController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllStudentApplicationsRequest request)
    {
        var result = await _mediator.Send(new GetAllStudentApplicationsQuery(request));

        return Ok(result);
    }
    [HttpGet("GetMyStudentApplications")]
    public async Task<IActionResult> GetMyStudentApplications([FromQuery] GetMyStudentApplicationsRequest request)
    {
        var result = await _mediator.Send(new GetMyStudentApplicationsQuery { Request = request });

        return Ok(result);
    }

    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateStudentApplicationDto Dto)
    {
        var result = await _mediator.Send(new CreateStudentApplicationCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromForm] CreateStudentApplicationDto Dto)
    {
        var result = await _mediator.Send(new UpdateStudentApplicationCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }
    [HttpPut("EditRequest")]
    public async Task<IActionResult> EditRequest(EditRequestCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("UpdateStatus/{Id:guid}")]
    public async Task<IActionResult> UpdateStatus( Guid Id , StudentApplicationStatus status)
    {
        var result = await _mediator.Send(new UpdateStatusCommand { Id = Id , Status = status});
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    //[HttpDelete("{id:guid}")]
    //public async SchoolTask<IActionResult> Delete(Guid id)
    //{
    //    var result = await _mediator.Send(new DeleteStudentApplicationCommand { Id = id });
    //    return Ok(result);
    //}
}

