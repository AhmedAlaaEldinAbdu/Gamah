

namespace GradeX.Application.Features.Students.Commands.Delete
{
    public class DeleteStudentCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}