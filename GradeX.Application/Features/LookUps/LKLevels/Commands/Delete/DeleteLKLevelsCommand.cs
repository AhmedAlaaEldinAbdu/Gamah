

namespace GradeX.Application.Features.LKLevels.Commands.Delete
{
    public class DeleteLKLevelsCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}