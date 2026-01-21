using GradeX.Api.Controllers;
using GradeX.Application.Features.School.JobAdvertisment.Command.Create;
using GradeX.Application.Features.School.JobAdvertisment.Command.Delete;
using GradeX.Application.Features.School.JobAdvertisment.Command.Update;
using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetAll;
using GradeX.Application.Features.School.JobAdvertisment.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    public class JobAdvertismentController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateJobAdvertismentDto dto)
        {
            var command = new CreateJobAdvertismentCommand
            {
                CreateJobAdvertismentDto = dto
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }


        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromForm] CreateJobAdvertismentDto Dto)
        {
            var result = await _mediator.Send(new UpdateJobAdvertismentCommand { Id = Id, requestDto = Dto });
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteJobAdvertismentCommand { Id = id });
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetJobAdvertismentByIdQuery { Id = id });
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllJobAdvertismentBySchoolIdQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
    }
}
