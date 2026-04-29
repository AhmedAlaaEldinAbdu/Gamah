

namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionTeacherCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}