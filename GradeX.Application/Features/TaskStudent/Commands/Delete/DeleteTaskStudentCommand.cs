

namespace GradeX.Application.Features.TaskStudents.Commands.Delete
{
    public class DeleteTaskStudentCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}