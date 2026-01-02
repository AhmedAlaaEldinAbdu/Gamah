using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Tasks;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKSchoolStage : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<ExperainceStage> ExperainceStages { get; set; } = new HashSet<ExperainceStage>();

        public virtual ICollection<SchoolStage> SchoolStages { get; set; } = new HashSet<SchoolStage>();
        public virtual ICollection<MaterialStage> MaterialStages { get; set; } = new HashSet<MaterialStage>();
        public virtual ICollection<JobAdvertisementSchoolStage> JobAdvertisementSchoolStage { get; set; } = new HashSet<JobAdvertisementSchoolStage>();
        public virtual ICollection<ApplicationsJobAdvertisement> ApplicationsJobAdvertisements { get; set; } = new HashSet<ApplicationsJobAdvertisement>(); //المزايا

        public virtual ICollection<AcademicCalendar> AcademicCalendars { get; set; } = new HashSet<AcademicCalendar>(); // التقويم الاكاديمي
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>(); // الحصص
        public virtual ICollection<Preparation> Preparations { get; set; } = new HashSet<Preparation>(); // التحضير
        public virtual ICollection<SchoolTask> SchoolTasks { get; set; } = new HashSet<SchoolTask>(); 
        public virtual ICollection<Grade> Grades { get; set; } = new HashSet<Grade>(); 
        //public virtual ICollection<Domain.Entities.School.ac> AcademicCalendarStages { get; set; } = new HashSet<AcademicCalendarStage>(); // التقويم الاكاديمي
    }
}
