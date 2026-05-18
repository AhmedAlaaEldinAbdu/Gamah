
namespace GradeX.Application.Features.SchoolTask.Queries.GetAllHomeWorksByStudentId
{
    public class GetAllHomeWorksByStudentIdRequest
    {
        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 1;
        public string? Search { get; set; }
        public DateTime? Date { get; set; }
        public EvaluationGrade? EvaluationGrade { get; set; }

    }
}
