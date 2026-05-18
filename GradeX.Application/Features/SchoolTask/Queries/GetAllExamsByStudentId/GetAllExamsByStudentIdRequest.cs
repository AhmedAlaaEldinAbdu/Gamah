namespace GradeX.Application.Features.SchoolTask.Queries.GetAllExamsByStudentId
{
    public class GetAllExamsByStudentIdRequest
    {
        public int PageSize { get; set; } =10;
        public int PageIndex { get; set; } = 1;
        public string? Search {  get; set; }
        public DateTime? Date { get; set; }

        public TaskTypeFilter? TaskType { get; set; }
        public EvaluationGrade? EvaluationGrade { get; set; }

    }

    public enum TaskTypeFilter
    {
        Quiz = 4,            // اختبار كويز
        MonthlyExam = 5,     // اختبار شهري
        MidTermExam = 6      // اختبار ميدتريم
    }
}
