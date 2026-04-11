using GradeX.Api.Controllers;
using GradeX.Application.Features.School.Lessons.Command.Delete;
using GradeX.Application.Features.School.Lessons.Command.DeleteMobile;
using GradeX.Application.Features.School.Lessons.Command.Edit;
using GradeX.Application.Features.School.Lessons.Command.EditMobile;
using GradeX.Application.Features.School.Lessons.Command.Insert;
using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetAll;
using GradeX.Application.Features.School.Lessons.Queries.GetById;
using GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile;
using GradeX.Application.Features.School.Lessons.Queries.GetByStudentId;
using GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId;
using GradeX.Application.Features.School.Lessons.Queries.GetLessonsWithPreparation;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School.Lessons
{
    public class LessonsController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateLessonDto Dto)
        {
            var result = await _mediator.Send(new InsertLessonCommand(Dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromForm] List<EditLessonDto> dto)
        {
            var command = new EditLessonCommand(
                dto 
            );

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPut("mobile")]
        public async Task<IActionResult> UpdateMobile(Guid Id , [FromForm] EditLessonMobileRequest dto)
        {
            var command = new EditLessonMobileCommand(Id,
                dto
            );

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeleteLessonCommand { Id = Id });
            return Ok(result);
        }
        [HttpDelete("mobile/{Id:guid}")]
        public async Task<IActionResult> DeleteMobile(Guid Id)
        {
            var result = await _mediator.Send(new DeleteLessonMobileCommand(Id));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetLessonByIdQuery { Id = id });
            return Ok(result);
        }
        [HttpGet("mobile/{id}")]
        public async Task<IActionResult> GetByIdMobile(Guid id)
        {
            var result = await _mediator.Send(new GetLessonByIdMobileQuery(id));
            return Ok(result);
        }
       
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAlLessonQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpGet("studentId")]
        public async Task<IActionResult> GetByStudentId(Guid studentId ,[FromQuery] GetLessonsByStudentIdRequest dto)
        {
            var result = await _mediator.Send(new GetLessonsByStudentIdQuery(dto, studentId));
            return Ok(result);
        }

        [HttpGet("teacherId")]
        public async Task<IActionResult> GetByTeacherId(Guid teacherId, [FromQuery] GetLessonsByTeacherIdRequest dto)
        {
            var result = await _mediator.Send(new GetLessonsByTeacherIdQuery(teacherId , dto));
            return Ok(result);
        }

        [HttpGet("LessonsWithPreparation")]
        public async Task<IActionResult> GetLessonsWithPreparation(Guid teacherId, [FromQuery] GetLessonsWithPreparationRequest dto)
        {
            var result = await _mediator.Send(new GetLessonsWithPreparationQuery( dto , teacherId));
            return Ok(result);
        }
       
    }
}
