

namespace GradeX.Application.Features.TeacherAssignments.Commands.Delete
{
    public class DeleteTeacherAssignmentCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}