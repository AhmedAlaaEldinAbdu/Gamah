
using GradeX.Api.Controllers;
using GradeX.Application.Features.School.AcademicCalendar.Command.Create;
using GradeX.Application.Features.School.AcademicCalendar.Command.Delete;
using GradeX.Application.Features.School.AcademicCalendar.Command.Update;
using GradeX.Application.Features.School.AcademicCalendar.Dto;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetById;
using GradeX.Application.Features.School.TuitionFees.Command.Create;
using GradeX.Application.Features.School.TuitionFees.Command.Delete;
using GradeX.Application.Features.School.TuitionFees.Command.Update;
using GradeX.Application.Features.School.TuitionFees.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School
{

    public class AcademicCalendarController : BaseController
    {
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetAcademicCalendarByIdQuery(Id));
            return Ok(result);
        }

        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAcademicCalendarDto dto)
        {
            var result = await _mediator.Send(new CreateAcademicCalendarCommand(dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Update 
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(Guid Id, [FromBody] CreateAcademicCalendarDto dto)
        {
            var result = await _mediator.Send(new UpdateAcademicCalendarCommand(Id, dto));
            return Ok(result);
        }

        /// <summary>
        /// ?? Delete  by ID
        /// </summary>
        [HttpDelete("{Id:guid}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeleteAcademicCalendarCommand(Id));
            return Ok(result);
        }
    }
}
