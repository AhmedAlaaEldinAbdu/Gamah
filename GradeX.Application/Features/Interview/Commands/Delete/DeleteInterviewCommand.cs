

namespace GradeX.Application.Features.Interviews.Commands.Delete
{
    public class DeleteInterviewCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}