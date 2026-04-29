using GradeX.Api.Controllers;
using GradeX.Application.Features.Student.Attendance.Command.Create;
using GradeX.Application.Features.Student.Attendance.Command.CreateList;
using GradeX.Application.Features.Student.Attendance.Command.CreateListMobile;
using GradeX.Application.Features.Student.Attendance.Command.Edit;
using GradeX.Application.Features.Student.Attendance.Command.EditMobile;
using GradeX.Application.Features.Student.Attendance.Dto;
using GradeX.Application.Features.Student.Attendance.Queries.GetAll;
using GradeX.Application.Features.Student.Attendance.Queries.GetAllByClassRoomId;
using GradeX.Application.Features.Student.Attendance.Queries.GetById;
using GradeX.Application.Features.Student.Attendance.Queries.GetBySchoolBranchId;
using GradeX.Application.Features.Student.Attendance.Queries.GetStatusByStudentId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Students
{
   
    public class StudentAttendanceController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentAttendanceDto dto)
        {
            var result = await _mediator.Send(new CreateStudentAttendanceCommand(dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Edit(Guid Id, [FromBody] CreateStudentAttendanceDto dto)
        {
            var result = await _mediator.Send(new EditStudentAttendanceCommand(Id, dto));
            return Ok(result);
        }
        [HttpPut("mobile/{Id:guid}")]
        public async Task<IActionResult> EditMobile(Guid Id, [FromBody] CreateStudentAttendanceDto dto)
        {
            var result = await _mediator.Send(new EditStudentAttendanceMobileCommand(Id, dto));
            return Ok(result);
        }


        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllStudentAttendanceRequest request)
        {
            var result = await _mediator.Send(new GetAllStudentAttendanceQuery(request));
            return Ok(result.Data);
        }

        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetStudentAttendanceByIdQuery(Id));
            return Ok(result.Data);
        }


        [HttpPost("bulk-create")]
        public async Task<IActionResult> CreateBulkAttendance([FromBody] List<CreateStudentAttendanceListRequest> dto)
        {
            var result = await _mediator.Send(new CreateStudentAttendanceListCommand(dto));
            return Ok(result);
        }

        [HttpPost("bulk-create/mobile")]
        public async Task<IActionResult> CreateBulkAttendanceMobile(CreateStudentAttendanceListMobileRequest dto)
        {
            var result = await _mediator.Send(new CreateStudentAttendanceListMobileCommand(dto));
            return Ok(result);
        }


        [HttpGet("by-branch")]
        public async Task<IActionResult> GetAttendanceByBranch([FromQuery] GetStudentAttendsByBranchIdRequest request)
        {
            var result = await _mediator.Send(new GetStudentAttendsBySchoolBranchIdQuery(request));
            return Ok(result.Data);
        }


        [HttpGet("Status/{studentId:guid}")]
        public async Task<IActionResult> GetAttendanceStatus(Guid studentId , DateTime? date = null)
        {
            var result = await _mediator.Send(new GetAttendanceStatusByStudentIdQuery(new GetAttendanceStatusByStudentIdRequest() { StudentId = studentId , Date = date}));
            return Ok(result.Data);
        }
        [HttpGet("by-classRoom/{schoolBrancheId:guid}/{classRoomId:guid}")]
        public async Task<IActionResult> GetAttendanceByclassRoom(Guid schoolBrancheId , Guid classRoomId, [FromQuery] GetAllAttendanceByClassRoomIdRequest request)
        {
            var result = await _mediator.Send(new GetAllAttendanceByClassRoomIdQuery(classRoomId, schoolBrancheId, request));
            return Ok(result.Data);
        }

    }
}
