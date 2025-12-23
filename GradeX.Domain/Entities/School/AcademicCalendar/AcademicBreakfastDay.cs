

namespace GradeX.Domain.Entities.School
{
    public class AcademicBreakfastDay : BaseAuditableEntity
    {
        public Guid AcademicBreakfastId { get; set; }
        public virtual AcademicBreakfast AcademicBreakfast { get; set; }

        public DayOfWeek Day { get; set; }
    }
}
