using GradeX.Api.Controllers;

using GradeX.Application.Features.Student.StudentReminder.Command.Create;
using GradeX.Application.Features.Student.StudentReminder.Dto;
using GradeX.Application.Features.Student.StudentReminder.Query.GetById;
using GradeX.Application.Features.Student.StudentReminder.Query.GetByStudentId;

using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Students
{
    public class ReminderController : BaseController
    {
        [HttpGet("StudentReminders/{studentId:guid}")]
        public async Task<IActionResult> GetAll(Guid studentId)
        {
            var result = await _mediator.Send(new GetStudentReminderByStudentIdQuery(studentId));

            return Ok(result);
        }

        /// <summary>
        /// ?? Get  by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetStudentReminderByIdQuery (id));
            return Ok(result);
        }

        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateStudentReminderDto Dto)
        {
            var result = await _mediator.Send(new CreateStudentReminderCommand(Dto));
            return Ok(result);
        }
    }
}
