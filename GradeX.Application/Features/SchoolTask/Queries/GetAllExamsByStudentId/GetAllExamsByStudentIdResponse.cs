using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetAllExamsByStudentId
{
    public class GetAllExamsByStudentIdResponse : PaginationResultDto
    {
        public List<GetAllExamsByStudentIdDto> Exams { get; set; } = new();
    }
}
