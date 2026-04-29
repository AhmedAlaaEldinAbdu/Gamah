

namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskTeacherCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}