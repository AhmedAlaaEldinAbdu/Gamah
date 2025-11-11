
namespace GradeX.Application.Features.Classrooms.Queries.GetById
{
    public class GetClassroomByIdQuery : IRequest<ResponseResult<ClassroomDto>>
    {
        public Guid Id { get; set; }
    }
}