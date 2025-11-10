namespace GradeX.Domain.Entities.Education
{
    public class Classroom : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public virtual AcademicSystem AcademicSystem { get; set; }
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }

        public string Name { get; set; }
        public string? Alias { get; set; }

        public string StudentNumber { get; set; }
        public string? Note { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }



    }
}
