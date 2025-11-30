using GradeX.Api.Controllers;
using GradeX.Application.Features.LKJobBenefit.Commands.Create;
using GradeX.Application.Features.LKJobBenefit.Commands.Delete;
using GradeX.Application.Features.LKJobBenefit.Commands.Update;
using GradeX.Application.Features.LKJobBenefit.Queries.GetAll;
using GradeX.Application.Features.LKJobBenefit.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKJobBenefit
{
    public class LKJobBenefitController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllLKJobBenefitQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetLKJobBenefitByIdQuery { Id = id });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLKJobBenefitDto Dto)
        {
            var result = await _mediator.Send(new CreateLKJobBenefitCommand { Dto = Dto });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateLKJobBenefitDto Dto)
        {
            var result = await _mediator.Send(new UpdateLKJobBenefitCommand { Id = Id, Dto = Dto });
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteLKJobBenefitCommand { Id = id });
            return Ok(result);
        }
    }
}
