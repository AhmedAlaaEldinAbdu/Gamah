using GradeX.Api.Controllers;
using GradeX.Application.Features.School.School.Command.CreateSchool;
using GradeX.Application.Features.School.School.Command.UpdateSchool;
using GradeX.Application.Features.School.School.Command.UpdateSchoolStatus;
using GradeX.Application.Features.School.School.Dtos;
using GradeX.Application.Features.School.School.Queries.GetAll;
using GradeX.Application.Features.School.School.Queries.GetById;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    public class SchoolController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SchoolDto schoolDto)
        {
            var command = new CreateSchoolCommand
            {
                createSchoolDto = schoolDto
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid Id, [FromForm] SchoolDto Dto)
        {
            var result = await _mediator.Send(new UpdateSchoolCommand
            {
                Id = Id,
                SchoolDto = Dto
            });
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] Domain.Enums.SchoolStatus status)
        {
            var result = await _mediator.Send(new UpdateSchoolStatusCommand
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
        [FromQuery] SchoolStatus? schoolStatus = null,
        [FromQuery] Guid? academicSystemId = null,
        [FromQuery] Guid? lKCountries = null,
        [FromQuery] string? region = null,
        [FromQuery] string? neighborhood = null,
        [FromQuery] string? searchTerm = null)
        {
            var result = await _mediator.Send(new GetAllSchoolQuery
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                AcademicSystemId = academicSystemId,
                LKCountries = lKCountries,
                Region = region,
                Neighborhood = neighborhood,
                SchoolStatuses = schoolStatus.HasValue
                    ? new List<SchoolStatus> { schoolStatus.Value }
                    : null
            });

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetSchoolByIdQuery { Id = id });
            return Ok(result);
        }
        [HttpGet("location/filters")]
        public async Task<IActionResult> GetSchoolLocationFilters()
        {
            var result = await _mediator.Send(new GetAllSchoolLocationFiltersQuery());
            return Ok(result.Value);
        }

    }
}
