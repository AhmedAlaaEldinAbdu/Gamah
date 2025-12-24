using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonCommand : IRequest<ResponseResult<LessonDto>>
    {
        public InsertLessonCommand(CreateLessonDto lessonDto)
        {
            LessonDto = lessonDto;
        }

        public CreateLessonDto LessonDto { get; set; }
    }
}
