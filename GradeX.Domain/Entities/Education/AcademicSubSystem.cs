using GradeX.Domain.Common;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicSubSystem : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid AcademicSystemId { get; set; }
        public virtual AcademicSystem AcademicSystem { get; set; }
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    }
}
