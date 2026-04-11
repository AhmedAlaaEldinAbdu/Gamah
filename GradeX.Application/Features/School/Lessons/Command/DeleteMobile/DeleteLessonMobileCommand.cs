
using GradeX.Application.Common.Response;

namespace GradeX.Application.Features.School.Lessons.Command.DeleteMobile
{
    public class DeleteLessonMobileCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeleteLessonMobileCommand(Guid id)
        {
            Id = id;
        }
    }
}
