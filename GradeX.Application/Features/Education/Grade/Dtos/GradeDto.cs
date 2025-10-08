namespace GradeX.Application.Features.Education.Grade.Dtos
{
    public class GradeDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
    }
}
