

namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}