

namespace GradeX.Application.Features.LKQualifications.Commands.Delete
{
    public class DeleteLKQualificationCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}