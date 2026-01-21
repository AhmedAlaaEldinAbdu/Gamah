

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Delete
{
    public class DeleteLKTeacherLevelCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}