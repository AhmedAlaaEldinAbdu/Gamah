
using GradeX.Api.Controllers;
using GradeX.Application.Features.Student.StudentHomework.Query.GetById;
using GradeX.Application.Features.Student.StudentHomework.Query.GetByStudentId;
using GradeX.Application.Features.StudentHomework.Command.Create;
using GradeX.Application.Features.StudentHomework.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Students
{
 
    public class HomeworkController : BaseController
    {
        [HttpGet("StudentHomeworks/{studentId:guid}")]
        public async Task<IActionResult> GetAll(Guid studentId, [FromQuery] string lang = "ar")
        {
            var result = await _mediator.Send(new GetStudentHomeworkByStudentIdQuery { Language = lang, StudentId = studentId });

            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id , [FromQuery] string lang = "ar")
        {
            var result = await _mediator.Send(new GetStudentHomeworkByIdQuery { Id = id , Language = lang });
            return Ok(result);
        }

        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateStudentHomeworkDto Dto)
        {
            var result = await _mediator.Send(new CreateStudentHomeworkCommand(  Dto ));
            return Ok(result);
        }

    }
}
