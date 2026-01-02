using GradeX.Domain.Entities.Books;
using GradeX.Domain.Entities.Calendar;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Students;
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

        public Guid? LKSchoolStageId { get; set; }
        public virtual LKSchoolStage? LKSchoolStage { get; set; }
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
        public virtual ICollection<BookGrade> BookGrades { get; set; } = new HashSet<BookGrade>();
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه
        public virtual ICollection<MonthlyCalendarGrade> MonthlyCalendarGrade { get; set; } = new HashSet<MonthlyCalendarGrade>();
        public virtual ICollection<TuitionFees>? TuitionFees { get; set; } = new HashSet<TuitionFees>(); // الرسوم الدراسيه
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>(); // الحصص
    }
}
