
using GradeX.Api.Controllers;
using GradeX.Application.Features.SystemSettings.Commands.Update;
using GradeX.Application.Features.SystemSettings.Queries.GetById;
using Microsoft.AspNetCore.Mvc;


public class SystemSettingController : BaseController
{

    /// <summary>
    /// ?? Get  by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetSystemSettingByIdQuery { Id = id });
        return Ok(result);
    }


    /// <summary>
    /// ?? Update 
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> Update( [FromBody] CreateSystemSettingDto Dto)
    {
        var result = await _mediator.Send(new UpdateSystemSettingCommand {  Dto = Dto });
        return Ok(result);
    }


}

