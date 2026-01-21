

namespace GradeX.Domain.Entities.School
{
    public class AcademicBreakDay : BaseAuditableEntity
    {
        public Guid AcademicBreakId { get; set; }
        public virtual AcademicBreak AcademicBreak { get; set; }
        public DayOfWeek Day { get; set; }

    }
}
