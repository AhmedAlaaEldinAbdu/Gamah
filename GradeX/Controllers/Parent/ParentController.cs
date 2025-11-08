using GradeX.Api.Controllers;
using GradeX.Application.Features.Leaves.Commands.Create;
using GradeX.Application.Features.Leaves.Commands.Update;
using GradeX.Application.Features.Leaves.Queries.GetById;
using GradeX.Application.Features.Parent.Command.ChangePasswoed;
using GradeX.Application.Features.Parent.Command.ConfiremOtp;
using GradeX.Application.Features.Parent.Command.Login;
using GradeX.Application.Features.Parent.Command.Registration;
using GradeX.Application.Features.Parent.Command.ResendOtp;
using GradeX.Application.Features.Parent.Command.ResetPassword;
using GradeX.Application.Features.Parent.Command.Update;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Parent
{
    [Route("api/[controller]")]
    [ApiController]

    public class ParentController : BaseController
    {
        [AllowAnonymous]

        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserRegisterDto Dto)
        {
            var result = await _mediator.Send(new RegistrationParentCommand { UserRegisterDto = Dto });
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDTO Dto)
        {
            var result = await _mediator.Send(new LoginParentCommand { DTO = Dto });
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("ResendOtp")]
        public async Task<IActionResult> ResendOtp(ResendOtpCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("ConfiremOtp")]
        public async Task<IActionResult> ConfiremOtp(ConfiremOtpCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto)
        {
            var result = await _mediator.Send(new ChangePasswordCommand {DTO =dto });
            return Ok(result);
        }
        [AllowAnonymous]

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDTO dto)
        {
            var result = await _mediator.Send( new ResetPasswordCommand { dTO=dto});
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateParentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, [FromQuery] string lang = "ar")
        {
            var result = await _mediator.Send(new GetParentByIdQuery
            {
                Id = id.ToString(),
                Language = lang.ToLower()
            });

            

            return Ok(result);
        }

    }
}
