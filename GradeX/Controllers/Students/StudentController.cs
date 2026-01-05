
using GradeX.Api.Controllers;
using GradeX.Application.Features.Student.Queries.GetByParentId;
using GradeX.Application.Features.StudentDelegation.Command.Create;
using GradeX.Application.Features.StudentDelegation.Command.Delete;
using GradeX.Application.Features.StudentDelegation.Command.Update;
using GradeX.Application.Features.StudentDelegation.Dto;
using GradeX.Application.Features.StudentDelegation.Query.GetAll;
using GradeX.Application.Features.StudentDelegation.Query.GetById;
using GradeX.Application.Features.Students.Commands.Create;
using GradeX.Application.Features.Students.Commands.Delete;
using GradeX.Application.Features.Students.Commands.Update;
using GradeX.Application.Features.Students.Queries.GetAll;
using GradeX.Application.Features.Students.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class StudentController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllStudentDelegationsRequest dto)
    {
        var result = await _mediator.Send(new GetAllStudentDelegationsQuery(dto));

        return Ok(result);
    }

    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetStudentDelegationByIdQuery(id));
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateStudentDelegationDto Dto)
    {
        var result = await _mediator.Send(new CreateStudentDelegationCommand(Dto));
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] Guid Id, [FromForm] CreateStudentDelegationDto Dto)
    {
        var result = await _mediator.Send(new UpdateStudentDelegationCommand(Id , Dto));
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteStudentDelegationCommand(id));
        return Ok(result);
    }
}

