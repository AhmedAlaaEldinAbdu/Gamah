using GradeX.Api.Controllers;
using GradeX.Application.Features.School.School.Command.UpdateSchool;
using GradeX.Application.Features.School.School.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateSchoolDto command)
            => Ok(await Mediator
            .Send(new Application.Features.School.School.Command.CreateSchool.CreateSchoolCommand
            {
                createSchoolDto = command
            }));

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSchoolCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID_MISMATCH");

            var result = await Mediator.Send(command);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
