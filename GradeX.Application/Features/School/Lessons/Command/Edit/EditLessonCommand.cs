using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonCommand : IRequest<ResponseResult<LessonDto>>
    {
        public EditLessonCommand(CreateLessonDto lessonDto, Guid id)
        {
            LessonDto = lessonDto;
            Id = id;
        }
        public Guid Id { get; set; }
        public CreateLessonDto LessonDto { get; set; }
    }
}
