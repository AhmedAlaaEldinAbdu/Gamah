
namespace GradeX.Application.Features.TeacherAssignments.Queries.GetById
{
    public class GetTeacherAssignmentByIdQuery : IRequest<ResponseResult<TeacherAssignmentDto>>
    {
        public Guid Id { get; set; }
    }
}