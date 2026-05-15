

using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetAllHomeWorksByStudentId
{
    public class GetAllHomeWorksByStudentIdResponse : PaginationResultDto
    {
        public List<GetAllHomeWorksByStudentIdDto> Exams { get; set; } = new();
    
    }
}
