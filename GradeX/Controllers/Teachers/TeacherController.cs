using GradeX.Api.Controllers;
using GradeX.Application.Features.Interviews.Queries.GetAll;
using GradeX.Application.Features.Parent.Command.Registration;
using GradeX.Application.Features.Teachers.Command.Registration;
using GradeX.Application.Features.Teachers.Query.GetAll;
using GradeX.Application.Features.Teachers.Query.GetPersonalDateById;
using GradeX.Application.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Teachers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : BaseController
    {
        [AllowAnonymous]

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegistrationTeacherCommand command)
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
        [HttpGet("GetPersonalDateById")]
        public async Task<IActionResult> GetPersonalDateById([FromQuery] GetPersonalDateByIdQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }
    }
}
