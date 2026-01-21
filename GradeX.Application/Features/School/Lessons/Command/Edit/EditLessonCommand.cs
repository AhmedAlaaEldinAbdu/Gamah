using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonCommand : IRequest<ResponseResult<List<LessonDto>>>
    {
        public EditLessonCommand(ICollection<EditLessonDto> lessons)
        {
            Lessons = lessons;
        }
        public ICollection<EditLessonDto> Lessons { get; set; } = new HashSet<EditLessonDto>();
    }
}
