using GradeX.Application.Common.Response;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetTeacherProfileCompletion;

namespace GradeX.Controllers.Teachers
{
    public class TeacherController : BaseController
    {
        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegistrationTeacherCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Edit([FromForm] EditTeacherCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDTO Dto)
        {
            var result = await _mediator.Send(new LoginTeacherCommand { DTO = Dto });
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("ConfiremOtp")]
        public async Task<IActionResult> ConfiremOtp(ConfirmOtpTeacherCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("ResendPhoneOtp")]
        public async Task<IActionResult> ResendPhoneOtp(ResendPhoneOtpTeacherCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto)
        {
            var result = await _mediator.Send(new ChangePasswordTeacherCommand { DTO = dto });
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(RequestForgetPasswordDto dto)
        {
            var result = await _mediator.Send(new RequestForgetPasswordCommand { DTO = dto });
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("VerifyForgetPassword")]
        public async Task<IActionResult> VerifyForgetPassword(VerifyForgetPasswordDto dto)
        {
            var result = await _mediator.Send(new VerifyForgetPasswordCommand { DTO = dto });
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordTeacherDto dto)
        {
            var result = await _mediator.Send(new ResetPasswordTeacherCommand { dTO = dto });
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllTeacherQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
        [HttpGet("GetProfileByUserId")]
        public async Task<IActionResult> GetProfileByUserId()
        {
            var response = await _mediator.Send(new GetTeacherByIdMobileQuery());
            return Ok(response);
        }

        [HttpGet("ProfileCompletion")]
        public async Task<ActionResult<TeacherResponseResult<GetTeacherProfileCompletionDto>>> GetProfileCompletion()
        {
            var result = await _mediator.Send(new GetTeacherProfileCompletionQuery());

            return Ok(result);
        }

            [HttpGet("GetPersonalDateById")]
        public async Task<IActionResult> GetPersonalDateById([FromQuery] GetPersonalDateByIdQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("AppConfig")]
        public async Task<IActionResult> AppConfig([FromQuery] GetAppConfigQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
        [HttpGet("AppConfigUniversity")]
        public async Task<IActionResult> AppConfigUniversity([FromQuery] AppConfigUniversityQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
    }
}
