namespace GradeX.Application.Features.Education.Grade.Dtos
{
    public class CreateGradeDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public Guid? LKSchoolStageId { get; set; }
    }
}
