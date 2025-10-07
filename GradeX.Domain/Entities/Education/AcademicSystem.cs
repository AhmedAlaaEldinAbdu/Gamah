using GradeX.Domain.Common;
using GradeX.Domain.Enums;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicSystem : BaseAuditableEntity
    {
        public AcademicSystemType Type { get; set; }
        public virtual ICollection<AcademicSubSystem> SubSystems { get; set; } = new List<AcademicSubSystem>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
    }
}
