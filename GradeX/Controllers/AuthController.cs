using GradeX.Api.Controllers;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.ChangePassword;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.Login;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.Logout;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [AllowAnonymous]

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message, token = result.Token });
        }
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await _mediator.Send(new LogoutCommand());

            return Ok(new { message = "User logged out successfully" });

        }
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
             return Ok( await _mediator.Send(command));

          
        }
    }
}

