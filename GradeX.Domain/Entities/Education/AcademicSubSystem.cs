using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicSubSystem : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public virtual ICollection<AcademicsystemSubSystem> AcademicsystemSubSystems { get; set; } = new List<AcademicsystemSubSystem>();
        public virtual ICollection<Grade> Grades { get; set; } = new HashSet<Grade>();
        public virtual ICollection<Experaince> Experainces { get; set; } = new HashSet<Experaince>();
        public virtual ICollection<AcademicSubSystemSchool> AcademicSubSystemSchools { get; set; } = new HashSet<AcademicSubSystemSchool>();




    }
}
