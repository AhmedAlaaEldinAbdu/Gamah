namespace GradeX.Application.Features.SchoolTask.Dtos
{
    public class GetAllExamsByStudentIdDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid MaterialId { get; set; }
        public string? MaterialNameAr { get; set; }
        public string? MaterialNameEn { get; set; }

        public DateTime Date { get; set; }

        public TaskType TaskType { get; set; }
        public DateTime DeliveryDate { get; set; }
        public CorrectionType? CorrectionType { get; set; }

        public EvaluationGrade? EvaluationGrade { get; set; }
        public decimal? StudentScore { get; set; }   // درجة الطالب
        public decimal? MaxScore { get; set; }       // الدرجة النهائية

    }
}
