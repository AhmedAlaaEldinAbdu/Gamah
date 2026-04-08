
using GradeX.Api.Controllers;
using GradeX.Application.Features.StudentHomework.Command.Create;
using GradeX.Application.Features.StudentHomework.Dto;
using GradeX.Application.Features.StudentHomework.Query.GetById;
using GradeX.Application.Features.StudentHomework.Query.GetByStudentId;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Students
{
 
    public class HomeworkController : BaseController
    {
        [HttpGet("StudentHomeworks/{studentId:guid}")]
        public async Task<IActionResult> GetAll(Guid studentId)
        {
            var result = await _mediator.Send(new GetStudentHomeworkByStudentIdQuery { StudentId = studentId });

            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetStudentHomeworkByIdQuery { Id = id });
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
