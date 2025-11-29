using GradeX.Api.Controllers;
using GradeX.Application.Features.Teachers.Attendance.Command.Create;
using GradeX.Application.Features.Teachers.Attendance.Command.Edit;
using GradeX.Application.Features.Teachers.Attendance.Dto;
using GradeX.Application.Features.Teachers.Attendance.Queries.GetAll;
using GradeX.Application.Features.Teachers.Attendance.Queries.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Teachers
{

    public class TeacherAttendanceController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAttendanceDto dto)
        {
            var result = await _mediator.Send(new CreateAttendanceCommand(dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Edit(Guid Id , [FromBody] CreateAttendanceDto dto)
        {
            var result = await _mediator.Send(new EditAttendanceCommand(Id,dto));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllAttendanceRequest request)
        {
            var result = await _mediator.Send(new GetAllAttendanceQuery(request));
            return Ok(result.Data);
        }

        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetAttendanceByIdQuery(Id));
            return Ok(result.Data);
        }
    }

}
