using GradeX.Api.Controllers;
using GradeX.Application.Features.School.School.Command.UpdateSchool;
using GradeX.Application.Features.School.School.Command.UpdateSchoolStatus;
using GradeX.Application.Features.School.School.Dtos;
using GradeX.Application.Features.School.School.Queries.GetAll;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SchoolDto command)
            => Ok(await Mediator
            .Send(new Application.Features.School.School.Command.CreateSchool.CreateSchoolCommand
            {
                createSchoolDto = command
            }));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid Id, [FromForm] SchoolDto Dto)
        {
            var result = await Mediator.Send(new UpdateSchoolCommand
            {
                Id = Id,
                SchoolDto = Dto
            });
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] Domain.Enums.SchoolStatus status)
        {
            var result = await Mediator.Send(new UpdateSchoolStatusCommand
            {
                SchoolId = id,
                SchoolStatus = status
            });
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] SchoolStatus? schoolStatus = null)
        {
            var result = await Mediator.Send(new GetAllSchoolQuery
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SchoolStatus = schoolStatus
            });

            return Ok(result);
        }
    }
}
