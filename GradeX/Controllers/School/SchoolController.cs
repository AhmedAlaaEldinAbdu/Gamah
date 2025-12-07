using GradeX.Api.Controllers;
using GradeX.Application.Features.School.School.Command.CreateSchool;
using GradeX.Application.Features.School.School.Command.CreateSchoolUpdateRequest;
using GradeX.Application.Features.School.School.Command.UpdateSchool;
using GradeX.Application.Features.School.School.Command.UpdateSchoolStatus;
using GradeX.Application.Features.School.School.Command.UpdateWorkingHours;
using GradeX.Application.Features.School.School.Dtos;
using GradeX.Application.Features.School.School.Queries.GetAll;
using GradeX.Application.Features.School.School.Queries.GetById;
using GradeX.Application.Features.School.School.Queries.GetFilter;
using GradeX.Application.Features.Students.Queries.GetAll;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{
    public class SchoolController : BaseController
    {
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromForm] SchoolDto schoolDto)
        {
            var command = new CreateSchoolCommand
            {
                createSchoolDto = schoolDto
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        /// <summary>
        /// ?? Get all  with pagination
        /// </summary>
        [HttpGet("GetFilterSchool")]
        public async Task<IActionResult> GetFilterSchool([FromQuery] GetFilterSchoolQuery Query)
        {
            var result = await _mediator.Send(Query);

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

        [HttpPut("{Id}/WorkingHours")]
        public async Task<IActionResult> UpdateWorkingHours(Guid Id ,[FromForm] UpdateWorkingHoursRequest dto)
        {
            var result = await _mediator.Send(new UpdateWorkingHoursCommand(dto, Id));
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
        Guid id, [FromQuery] Domain.Enums.SchoolStatus status, [FromQuery] string? rejectionReason = null)
        {
            var result = await _mediator.Send(new UpdateSchoolStatusCommand
            {
                SchoolId = id,
                SchoolStatus = status,
                RejectionReason = rejectionReason
            });
            return Ok(result);
        }

        [HttpPost("{id}/update-request")]
        public async Task<IActionResult> CreateUpdateRequest(Guid id, [FromBody] string requestText)
        {
            var result = await _mediator.Send(new CreateSchoolUpdateRequestCommand
            {
                SchoolId = id,
                RequestText = requestText
            });

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] List<SchoolStatus>? schoolStatus = null,
        [FromQuery] Guid? academicSystemId = null,
        [FromQuery] Guid? lKCountryId = null,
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
                LKCountryId = lKCountryId,
                Region = region,
                Neighborhood = neighborhood,
                SchoolStatuses = schoolStatus != null && schoolStatus.Any()
                    ? schoolStatus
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

        [HttpGet("by-distance")]
        public async Task<IActionResult> GetSchoolsByDistance(
            
            [FromQuery] double? latitude,
            [FromQuery] double? longitude,
            [FromQuery] string? address,
            [FromQuery] Guid? academicSystemId,
            [FromQuery] SchoolGender? schoolGender,
            [FromQuery] List<Guid>? schoolStageIds,
            [FromQuery] bool isNearest = true,
            [FromQuery] string lang = "ar",
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchName = null )
        {

            var query = new GetSchoolsByDistanceQuery
            {
                Latitude = latitude,
                Longitude = longitude,
                Address = address,
                AcademicSystemId = academicSystemId,
                SchoolGender = schoolGender,
                LKSchoolStageIds = schoolStageIds,
                PageIndex = pageIndex,
                PageSize = pageSize,
                SearchName = searchName,
                IsNearset = isNearest,
                Language=lang
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
