using GradeX.Api.Controllers;
using GradeX.Application.Features.Education.Grade.Command.CreateGrade;
using GradeX.Application.Features.Education.Grade.Command.DeleteGrade;
using GradeX.Application.Features.Education.Grade.Command.UpdateGrade;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Application.Features.Education.Grade.Queries.GetAllGrades;
using GradeX.Application.Features.Education.Grade.Queries.GetGradeById;
using GradeX.Application.Features.Education.Grade.Queries.GetGradeBySubSystemId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.API.Controllers.Education
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : BaseController
    {

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var result = await Mediator.Send(new GetAllGradesQuery
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            });
            return Ok(result);
        }
        [HttpGet("GetGradeBySubSystemId")]
        public async Task<IActionResult> GetGradeBySubSystemId([FromQuery] GetGradeBySubSystemIdQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await Mediator.Send(new GetGradeByIdQuery { Id = id });
          
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] List<CreateGradeDto> command)
        {
            var result = await Mediator.Send(new CreateGradeCommand { createGradeDtos =command });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update( [FromBody] UpdateGradeCommand command)
        {
           

            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await Mediator.Send(new DeleteGradeCommand { Id = id });
                    return Ok(success);
        }
    }
}
