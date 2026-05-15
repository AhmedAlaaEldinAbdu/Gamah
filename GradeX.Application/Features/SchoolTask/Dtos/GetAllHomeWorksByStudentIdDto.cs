

namespace GradeX.Application.Features.SchoolTask.Dtos
{
    public class GetAllHomeWorksByStudentIdDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid MaterialId { get; set; }
        public string? MaterialNameAr { get; set; }
        public string? MaterialNameEn { get; set; }

        public DateTime Date { get; set; }

        public DateTime DeliveryDate { get; set; }
        public CorrectionType? CorrectionType { get; set; }

        public EvaluationGrade? EvaluationGrade { get; set; }
        public decimal? StudentScore { get; set; }   // درجة الطالب
        public decimal? MaxScore { get; set; }       // الدرجة النهائية
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public  List<string> SchoolTaskAttachment { get; set; } = new List<string>();
        public  List<string> TaskSubmissionAttachment { get; set; } = new List<string>();

    }


}
