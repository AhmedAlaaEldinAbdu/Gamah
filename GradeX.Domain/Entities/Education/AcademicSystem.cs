using GradeX.Domain.Common;
using GradeX.Domain.Enums;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicSystem : BaseAuditableEntity
    {
        public AcademicSystemType Type { get; set; }
        public virtual ICollection<AcademicsystemSubSystem> AcademicsystemSubSystem { get; set; } = new List<AcademicsystemSubSystem>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
    }
}
