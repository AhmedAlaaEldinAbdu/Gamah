
using GradeX.Api.Controllers;
using GradeX.Application.Features.Student.AssignToClassroom;
using GradeX.Application.Features.Student.Queries.GetByClassroomId;
using GradeX.Application.Features.Student.Queries.GetByFullName;
using GradeX.Application.Features.Student.Queries.GetByParentId;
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
    public async Task<IActionResult> GetAll([FromQuery] GetAllStudentsQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpPut("AssignToClassroomCommand")]
    public async Task<IActionResult> AssignToClassroomCommand(AssignToClassroomCommand Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("ByParentId")]
    public async Task<IActionResult> GetStudents([FromQuery] GetByParentIdQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }
    [HttpGet("GetByClassroomId")]
    public async Task<IActionResult> GetStudents([FromQuery] GetByClassroomIdQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }

    /// <summary>
    /// ?? Get  by full name
    /// </summary>
    [HttpGet("GetStudentByFullName")]
    public async Task<IActionResult> GetStudentByFullName(Guid schoolBrancheId , string fullName)
    {
        var result = await _mediator.Send(new GetStudentByFullNameQuery { SchoolBrancheId = schoolBrancheId , FullName =fullName });
        return Ok(result);
    }
    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetStudentByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateStudentDto Dto)
    {
        var result = await _mediator.Send(new CreateStudentCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] Guid Id, [FromForm] string ImagePath, [FromForm] CreateStudentDto Dto)
    {
        var result = await _mediator.Send(new UpdateStudentCommand { Id = Id, ProfilePicturePath = ImagePath, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteStudentCommand { Id = id });
        return Ok(result);
    }
}

