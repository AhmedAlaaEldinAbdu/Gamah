

namespace GradeX.Application.Features.TeacherMessages.Commands.Delete
{
    public class DeleteTeacherMessageCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}