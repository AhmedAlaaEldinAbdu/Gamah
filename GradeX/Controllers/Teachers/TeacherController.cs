using GradeX.Api.Controllers;
using GradeX.Application.Features.Parent.Command.ConfiremOtp;
using GradeX.Application.Features.Student.Queries.GetByParentId;
using GradeX.Application.Features.Teachers.Command.ConfirmOtp;
using GradeX.Application.Features.Teachers.Command.Login;
using GradeX.Application.Features.Teachers.Command.Registration;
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
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllTeacherQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromQuery] GetTeacherByIdQuery Query)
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
    }
}
