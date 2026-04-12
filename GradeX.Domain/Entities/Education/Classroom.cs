using GradeX.Domain.Entities.Calendar;
using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.DailyReports;
using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Notes;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.Tasks;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Education
{
    public class Classroom : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public virtual AcademicSystem AcademicSystem { get; set; }
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();
        public virtual ICollection<DailyReport> DailyReports { get; set; } = new HashSet<DailyReport>();

        public string Name { get; set; }
        public string? NameEn { get; set; }

        public string? Alias { get; set; }
        public string? AliasEn { get; set; }

        public int StudentNumber { get; set; }
        public string? Note { get; set; }
        public string? NoteEn { get; set; }

        public string? ImagePath { get; set; }
        public virtual ICollection<TeacherAssignmentClassroom> Classrooms { get; set; }
           = new HashSet<TeacherAssignmentClassroom>();
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<MonthlyCalendarClass> MonthlyCalendarClass { get; set; } = new HashSet<MonthlyCalendarClass>();
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>();
        public virtual ICollection<PreparationClassRoom> PreparationClassRooms { get; set; }  // التحضير
        public virtual ICollection<SchoolTask> SchoolTasks { get; set; } = new HashSet<SchoolTask>();
        public virtual ICollection<Note> Notes { get; set; } = new HashSet<Note>();
        public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();





    }
}
