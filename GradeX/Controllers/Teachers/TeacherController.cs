using GradeX.Api.Controllers;
using GradeX.Application.Features.Teachers.Command.ChangePassword;
using GradeX.Application.Features.Teachers.Command.ConfirmOtp;
using GradeX.Application.Features.Teachers.Command.Edit;
using GradeX.Application.Features.Teachers.Command.Login;
using GradeX.Application.Features.Teachers.Command.Registration;
using GradeX.Application.Features.Teachers.Command.ResendOtp;
using GradeX.Application.Features.Teachers.Command.ResetPassword;
using GradeX.Application.Features.Teachers.Query.AppConfig;
using GradeX.Application.Features.Teachers.Query.GetAll;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Features.Teachers.Query.GetPersonalDateById;
using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        [HttpPost("ResendOtp")]
        public async Task<IActionResult> ResendOtp(ResendOtpTeacherCommand command)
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
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDTO dto)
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
        [HttpGet("GetById")]
        public async Task<IActionResult> GetByIdMobile([FromQuery] GetTeacherByIdMobileQuery Query)
        {
            var result = await _mediator.Send(Query);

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
    }
}
