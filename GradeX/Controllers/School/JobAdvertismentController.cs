using GradeX.Api.Controllers;
using GradeX.Application.Features.Materials.Commands.Create;
using GradeX.Application.Features.Materials.Commands.Update;
using GradeX.Application.Features.Materials.Queries.GetById;
using GradeX.Application.Features.School.JobAdvertisment.Command.Create;
using GradeX.Application.Features.School.JobAdvertisment.Command.Update;
using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    public class JobAdvertismentController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateJobAdvertismentDto Dto)
        {
            var result = await _mediator.Send(new CreateJobAdvertismentCommand { CreateJobAdvertismentDto = Dto });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateJobAdvertismentDto Dto)
        {
            var result = await _mediator.Send(new UpdateJobAdvertismentCommand { Id = Id, requestDto = Dto });
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetJobAdvertismentByIdQuery { Id = id });
            return Ok(result);
        }
    }
}
