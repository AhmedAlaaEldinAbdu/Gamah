
using GradeX.Api.Controllers;
using GradeX.Application.Features.StudentApplications.Commands.Create;
using GradeX.Application.Features.StudentApplications.Commands.Delete;
using GradeX.Application.Features.StudentApplications.Commands.Update;
using GradeX.Application.Features.StudentApplications.Queries.GetAll;
using GradeX.Application.Features.StudentApplications.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class StudentApplicationController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    //[HttpGet]
    //public async SchoolTask<IActionResult> GetAll([FromQuery] GetAllStudentApplicationsQuery Query)
    //{
    //    var result = await _mediator.Send(Query);

    //    return Ok(result);
    //}
    [HttpGet("GetMyStudentApplications")]
    public async Task<IActionResult> GetMyStudentApplications([FromQuery] GetMyStudentApplicationsQuery Query)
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
    //[HttpPut]
    //public async SchoolTask<IActionResult> Update(Guid Id, [FromBody] CreateStudentApplicationDto Dto)
    //{
    //    var result = await _mediator.Send(new UpdateStudentApplicationCommand { Id = Id, Dto = Dto });
    //    return Ok(result);
    //}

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

