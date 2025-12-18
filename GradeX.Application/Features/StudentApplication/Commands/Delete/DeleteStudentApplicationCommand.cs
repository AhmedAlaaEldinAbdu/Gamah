

namespace GradeX.Application.Features.StudentApplications.Commands.Delete
{
    public class DeleteStudentApplicationCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}