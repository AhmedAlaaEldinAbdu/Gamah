namespace GradeX.Domain.Entities.School
{
    public class AcademicSystemSchool : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public virtual Education.AcademicSystem AcademicSystem { get; set; }
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}
