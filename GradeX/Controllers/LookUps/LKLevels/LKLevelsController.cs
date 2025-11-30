using GradeX.Api.Controllers;
using GradeX.Application.Features.LKLevels.Commands.Create;
using GradeX.Application.Features.LKLevels.Commands.Delete;
using GradeX.Application.Features.LKLevels.Commands.Update;
using GradeX.Application.Features.LKLevels.Queries.GetAll;
using GradeX.Application.Features.LKLevels.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKLevels
{
    public class LKLevelsController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllLKLevelsQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetLKLevelByIdQuery { Id = id });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLKLevelsDto Dto)
        {
            var result = await _mediator.Send(new CreateLKLevelsCommand { Dto = Dto });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKLevelsDto Dto)
        {
            var result = await _mediator.Send(new UpdateLKLevelsCommand { Id = Id, Dto = Dto });
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteLKLevelsCommand { Id = id });
            return Ok(result);
        }
    }
}
