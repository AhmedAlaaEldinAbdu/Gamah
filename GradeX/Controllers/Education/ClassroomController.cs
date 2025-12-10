
using GradeX.Api.Controllers;
using GradeX.Application.Features.Classrooms.Commands.Create;
using GradeX.Application.Features.Classrooms.Commands.Delete;
using GradeX.Application.Features.Classrooms.Commands.Update;
using GradeX.Application.Features.Classrooms.Queries.GetAll;
using GradeX.Application.Features.Classrooms.Queries.GetById;
using GradeX.Application.Features.Education.Classroom.Commands.Create;
using GradeX.Application.Features.Education.Classroom.Queries.GetAllMobile;
using Microsoft.AspNetCore.Mvc;


public class ClassroomController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllClassroomsQuery Query)
    {
        var result = await _mediator.Send(Query);

        return Ok(result);
    }

    [HttpGet("ClassroomMobile")]
    public async Task<IActionResult> GetAllClassroomMobile([FromQuery] GetAllClassroomMobileQuery Query)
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
        var result = await _mediator.Send(new GetClassroomByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateClassroomBulkRequest request)
    {
        var command = new CreateClassroomCommand
        {
            Dtos = request.GetDtos()
        };

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromForm] Guid Id, [FromForm] string ImagePath, [FromForm] CreateClassroomDto Dto)
    {
        var result = await _mediator.Send(new UpdateClassroomCommand {ImagePath=ImagePath, Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteClassroomCommand { Id = id });
        return Ok(result);
    }
}

