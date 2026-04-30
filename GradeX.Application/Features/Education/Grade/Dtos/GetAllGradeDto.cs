namespace GradeX.Application.Features.Education.Grade.Dtos
{
    public class GetAllGradeDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        
        public int? age { get; set; }
        public int classroomCount { get; set; }
        public int ClassroomPrecentage { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public string? LKSchoolStageNameAr { get; set; }
        public string? LKSchoolStageNameEn { get; set; }
        public Guid AcademicSubSystemGradeId { get; set; }
        public AcademicSubSystemGradeDto AcademicSubSystemGradeDto { get; set; }
        public virtual ICollection<AcademicSystemsGradeDto> AcademicSystemsDto { get; set; } = new HashSet<AcademicSystemsGradeDto>();
    }
    public class AcademicSubSystemGradeDto
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
    }
    public class AcademicSystemsGradeDto
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }

    }
}
