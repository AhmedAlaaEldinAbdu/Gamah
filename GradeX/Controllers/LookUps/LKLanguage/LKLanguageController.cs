using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.Language.Command.Create;
using GradeX.Application.Features.LookUps.Language.Command.Delete;
using GradeX.Application.Features.LookUps.Language.Command.Update;
using GradeX.Application.Features.LookUps.Language.Dtos;
using GradeX.Application.Features.LookUps.Language.Queries.GetAll;
using GradeX.Application.Features.LookUps.Language.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKLanguage
{
    public class LKLanguageController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllLanguagesQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetLanguageByIdQuery { Id = id });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLanguageDto Dto)
        {
            var result = await _mediator.Send(new CreateLanguageCommand { Dto = Dto });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLanguageDto Dto)
        {
            var result = await _mediator.Send(new UpdateLanguageCommand { Id = Id, Dto = Dto });
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteLanguageCommand { Id = id });
            return Ok(result);
        }
    }
}
