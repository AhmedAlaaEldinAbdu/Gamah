using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.CancelMyApplyJob;
using GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmApproval;

namespace GradeX.Controllers.Teachers
{
    public class TeacherJobAdvertisementsController : BaseController
    {
        [HttpGet("GetAllJobAdvertismentByDistance")]
        public async Task<IActionResult> GetAllJobAdvertismentByDistance([FromQuery] GetAllJobAdvertismentByDistanceQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpPost("FavoriteJobAdvertisement")]
        public async Task<IActionResult> FavoriteJobAdvertisement(CreateFavoriteJobAdvertisementDto dto)
        {
            var result = await _mediator.Send(new PostFavoriteJobAdvertisementCommand { request = dto });
            return Ok(result);
        }

        [HttpDelete("FavoriteJobAdvertisement")]
        public async Task<IActionResult> FavoriteJobAdvertisement([FromForm] DeleteFavoriteJobAdvertisementCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("ApplyForJob")]
        public async Task<IActionResult> ApplyForJob([FromForm] CreateApplyForJobAdvertismentDto dto)
        {
            var result = await _mediator.Send(new ApplyForJobAdvertismentCommand(dto));
            return Ok(result);
        }

        [HttpPut("CancelMyApplicationJob/{applicationJobId}")]
        public async Task<IActionResult> CancelMyApplicationJob(Guid applicationJobId)
        {
            var result = await _mediator.Send(
                new CancelApplyForJobAdvertismentCommand(applicationJobId)
            );

            return Ok(result);
        }

        [HttpPut("ConfirmAppointment")]
        public async Task<IActionResult> ConfirmAppointment(ConfirmAppointmentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("ConfirmApproval")]
        public async Task<IActionResult> ConfirmApproval(ConfirmApprovalCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetAllMyApplicationJob")]
        public async Task<IActionResult> GetAllMyApplicationJob([FromQuery] GetMyApplicationJobQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpGet("GetMyApplicationJobById/{applicationJobId}")]
        public async Task<IActionResult> GetMyApplicationJobById(Guid applicationJobId)
        {
            var result = await _mediator.Send(
                new GetMyApplicationJobByIdQuery(applicationJobId)
            );

            return Ok(result);
        }
    }
}
