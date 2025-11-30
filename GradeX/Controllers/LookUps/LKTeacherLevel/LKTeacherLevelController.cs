
using GradeX.Api.Controllers;
using GradeX.Application.Features.LKTeacherLevels.Commands.Create;
using GradeX.Application.Features.LKTeacherLevels.Commands.Delete;
using GradeX.Application.Features.LKTeacherLevels.Commands.Update;
using GradeX.Application.Features.LKTeacherLevels.Queries.GetAll;
using GradeX.Application.Features.LKTeacherLevels.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class LKTeacherLevelController : BaseController
{
    /// <summary>
    /// ?? Get all  with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLKTeacherLevelsQuery Query)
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
        var result = await _mediator.Send(new GetLKTeacherLevelByIdQuery { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// ?? Create 
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLKTeacherLevelDto Dto)
    {
        var result = await _mediator.Send(new CreateLKTeacherLevelCommand { Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKTeacherLevelDto Dto)
    {
        var result = await _mediator.Send(new UpdateLKTeacherLevelCommand { Id = Id, Dto = Dto });
        return Ok(result);
    }

    /// <summary>
    /// ?? Delete  by ID
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLKTeacherLevelCommand { Id = id });
        return Ok(result);
    }
}

