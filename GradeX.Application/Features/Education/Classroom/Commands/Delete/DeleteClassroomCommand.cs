

namespace GradeX.Application.Features.Classrooms.Commands.Delete
{
    public class DeleteClassroomCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}