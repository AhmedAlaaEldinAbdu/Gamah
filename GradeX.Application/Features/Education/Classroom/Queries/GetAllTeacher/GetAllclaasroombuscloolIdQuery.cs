using GradeX.Application.Features.Education.Classroom.Dtos;

namespace GradeX.Application.Features.Education.Classroom.Queries.GetAllTeacher
{
    public class GetAllclaasroombuscloolIdQuery : IRequest<TeacherResponseResult<List<ClassroomTeacherDto>>>
    {
        public Guid? GradeId { get; set; }
        public Guid? SchoolBranchId { get; set; }
        public Guid? StageId { get;  set; }    
    }
}
