using GradeX.Domain.Entities.Books;
using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.DailyReports;
using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Notes;
using GradeX.Domain.Entities.School.Invoice;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.School.RegistrationAnouncements;
using GradeX.Domain.Entities.School.RegistrationAnouncements;
using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.Tasks;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Education
{
    public class Grade : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public virtual AcademicSubSystem AcademicSubSystem { get; set; }
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();

        public Guid? LKSchoolStageId { get; set; }
        public virtual LKSchoolStage? LKSchoolStage { get; set; }
        public virtual ICollection<DailyReport> DailyReports { get; set; } = new HashSet<DailyReport>(); //التقارير اليومية

        public virtual ICollection<RegistrationAnouncementGrade> RegistrationAnouncementGrade { get; set; } = new HashSet<RegistrationAnouncementGrade>(); //اعلان التسجيل

        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
        public virtual ICollection<BookGrade> BookGrades { get; set; } = new HashSet<BookGrade>();
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه
        public virtual ICollection<MonthlyCalendarGrade> MonthlyCalendarGrade { get; set; } = new HashSet<MonthlyCalendarGrade>();
        public virtual ICollection<TuitionFees>? TuitionFees { get; set; } = new HashSet<TuitionFees>(); // الرسوم الدراسيه
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>(); // الحصص
        public virtual ICollection<Note> Notes { get; set; } = new HashSet<Note>();

        public virtual ICollection<MaterialGrade> MaterialGrades { get; set; } = new HashSet<MaterialGrade>();
        public virtual ICollection<SchoolTask> SchoolTasks { get; set; } = new HashSet<SchoolTask>(); // المهام

        public virtual ICollection<Preparation> Preparations { get; set; } = new HashSet<Preparation>(); // التحضير  
        public virtual ICollection<AcademicCalendar> AcademicCalendars { get; set; } = new HashSet<AcademicCalendar>(); // التقويم الاكاديمي

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();  // الفاوتير
        public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();


    }
}
