

namespace GradeX.Domain.Entities.School
{
    public class AcademicCalendar : BaseAuditableEntity
    {
        // التقويم الاكاديمي
        public Guid SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches SchoolBranches { get; set; }
        
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public int? WeeksCount { get; set; }
        public int? LessonDuration{ get; set; }
        public virtual ICollection<AcademicCalendarStage> Stages { get; set; }  = new HashSet<AcademicCalendarStage>();
        public virtual  ICollection<AcademicDaySchedule> DaySchedules { get; set; } = new HashSet<AcademicDaySchedule>(); // الايام الدراسيه

        public virtual ICollection<AcademicBreak> Breaks { get; set; } = new List<AcademicBreak>(); // الراحه
        public virtual ICollection<AcademicAssembly> Assemblies { get; set; } = new List<AcademicAssembly>();
        public virtual ICollection<AcademicBreakfast> Breakfasts { get; set; } = new List<AcademicBreakfast>();
    }
}
