using GradeX.Api.Controllers;
using GradeX.Application.Features.School.AcademicCalendar.Command.Create;
using GradeX.Application.Features.School.AcademicCalendar.Command.Delete;
using GradeX.Application.Features.School.AcademicCalendar.Command.Update;
using GradeX.Application.Features.School.AcademicCalendar.Dto;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetAll;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetById;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetByStudentId;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Calendar
{

    public class AcademicCalendarController : BaseController
    {

        /// <summary>
        /// ?? GetById 
        /// </summary>
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetAcademicCalendarByIdQuery(Id));
            return Ok(result);
        }

        /// <summary>
        /// ?? GetAll 
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get(Guid schoolBranchId ,[FromQuery] GetAllAcademicCalendarsRequest request)
        {
            var result = await _mediator.Send(new GetAllAcademicCalendarsQuery(schoolBranchId,request));
            return Ok(result);
        }
        /// <summary>
        /// ?? GetbystudentId
        /// </summary>
        [HttpGet("StudentCalendar/{studentId:guid}")]
        public async Task<IActionResult> GetByStudentId(Guid studentId)
        {
            var result = await _mediator.Send(new GetAcademicCalendarByStudentIdQuery(studentId));
            return Ok(result);
        }
        /// <summary>
        /// ?? GetbyTeacherId 
        /// </summary>
        [HttpGet("TeacherCalendar/{teacherId:guid}")]
        public async Task<IActionResult> GetByTeacherId(Guid teacherId,[FromQuery] GetAcademicCalendarByTeacherIdRequest dto)
        {
            var result = await _mediator.Send(new GetAcademicCalendarByTeacherIdQuery(teacherId, dto));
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
