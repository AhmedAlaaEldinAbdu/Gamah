using GradeX.Application.Features.Student.Dtos;

namespace GradeX.Application.Features.Student.Queries.GetByClassroomId
{
    public class GetByClassroomIdQuery :IRequest<TeacherResponseResult<List<GetByClassroomDto>>>
    {
        public Guid ClassroomId { get; set; }
    }
}
