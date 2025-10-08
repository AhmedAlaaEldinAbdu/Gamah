using GradeX.Domain.Common;

namespace GradeX.Domain.Entities.Education
{
    public class Grade : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public virtual AcademicSubSystem AcademicSubSystem { get; set; }

    }
}
