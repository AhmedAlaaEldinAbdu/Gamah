using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Command.UpdateRequestStatus;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetAll;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetById;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetAll;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetById;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetAll;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetById;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetAll;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetById;

namespace GradeX.Controllers.Teachers
{
    public class TeacherRequestsController : BaseController
    {
        #region ApplyJobAdvertisment
        [HttpGet("apply-job-advertisment")]
        public async Task<IActionResult> GetAllApplyJobAdvertisment([FromQuery] GetAllTeacherRequestsApplyJobAdvertismentQuery query)
            => Ok(await _mediator.Send(query));

        [HttpGet("apply-job-advertisment/{applicationJobAdvertismentId}")]
        public async Task<IActionResult> GetApplyJobAdvertismentById(Guid applicationJobAdvertismentId)
            => Ok(await _mediator.Send(new GetTeacherRequestsApplyJobAdvertismentByIdQuery(applicationJobAdvertismentId)));
        #endregion

        #region EarlyLeave
        [HttpGet("early-leave")]
        public async Task<IActionResult> GetAllEarlyLeave([FromQuery] GetAllTeacherRequestEarlyLeaveQuery query)
            => Ok(await _mediator.Send(query));

        [HttpGet("early-leave/{id}")]
        public async Task<IActionResult> GetEarlyLeaveById(Guid id)
            => Ok(await _mediator.Send(new GetTeacherRequestEarlyLeaveByIdQuery(id)));

        [HttpPut("early-leave/update-status")]
        public async Task<IActionResult> UpdateEarlyLeaveStatus([FromBody] TeacherRequestEarlyLeaveCommand command)
            => Ok(await _mediator.Send(command));
        #endregion

        #region Message
        [HttpGet("message")]
        public async Task<IActionResult> GetAllMessage([FromQuery] GetAllTeacherRequestMessageQuery query)
            => Ok(await _mediator.Send(query));

        [HttpGet("message/{id}")]
        public async Task<IActionResult> GetMessageById(Guid id)
            => Ok(await _mediator.Send(new GetByTeacherRequestMessageIdQuery { Id = id }));
        #endregion

        #region Note
        [HttpGet("note")]
        public async Task<IActionResult> GetAllNote([FromQuery] GetAllTeacherRequestNoteQuery query)
            => Ok(await _mediator.Send(query));

        [HttpGet("note/{id}")]
        public async Task<IActionResult> GetNoteById(Guid id)
            => Ok(await _mediator.Send(new GetByTeacherRequestNoteIdQuery { Id = id }));
        #endregion
    }
}