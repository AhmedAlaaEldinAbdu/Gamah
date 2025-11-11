using GradeX.Domain.Common;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicSubSystem : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public virtual ICollection<AcademicsystemSubSystem> AcademicsystemSubSystem { get; set; } = new List<AcademicsystemSubSystem>();
        public virtual ICollection<Grade> Grades { get; set; } = new HashSet<Grade>();

    }
}
