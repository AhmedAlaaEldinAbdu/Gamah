using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetAll;
using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetById;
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
        #endregion
    }
}