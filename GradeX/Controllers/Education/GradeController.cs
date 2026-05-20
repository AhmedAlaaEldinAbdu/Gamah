using GradeX.Api.Controllers;
using GradeX.Application.Features.Education.Grade.Command.CreateGrade;
using GradeX.Application.Features.Education.Grade.Command.DeleteGrade;
using GradeX.Application.Features.Education.Grade.Command.UpdateGrade;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Application.Features.Education.Grade.Queries.GetAllGrades;
using GradeX.Application.Features.Education.Grade.Queries.GetGradeById;
using GradeX.Application.Features.Education.Grade.Queries.GetGradeBySubSystemId;
using GradeX.Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.API.Controllers.Education
{
    public class GradeController : BaseController
    {

        [HttpGet]
        [HasPermission(PermissionConstants.Academic.Stages.View)]

        public async Task<IActionResult> GetAll([FromQuery] GetAllGradesQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetGradeBySubSystemId")]
        public async Task<IActionResult> GetGradeBySubSystemId([FromQuery] GetGradeBySubSystemIdQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetAllTeacherGreade")]
        public async Task<IActionResult> GetAllTeacherGreade()
        {
            var result = await _mediator.Send(new GetAllTeacherGreadeQuery());
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetGradeByIdQuery { Id = id });

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] List<CreateGradeDto> command)
        {
            var result = await _mediator.Send(new CreateGradeCommand { createGradeDtos =command });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateGradeCommand command)
        {


            return Ok(await _mediator.Send(command));
        }

        [HttpDelete("{id:guid}")]
        [HasPermission(PermissionConstants.Academic.Stages.Edit)]

        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _mediator.Send(new DeleteGradeCommand { Id = id });
            return Ok(success);
        }
    }
}
