

namespace GradeX.Application.Features.StudentInterviews.Commands.Delete
{
    public class DeleteStudentInterviewCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}