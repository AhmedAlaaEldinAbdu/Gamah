using GradeX.Domain.Entities.Books;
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
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
        public virtual ICollection<BookGrade> BookGrades { get; set; } = new HashSet<BookGrade>();
        public virtual ICollection<JobAdvertisementGrade> JobAdvertisementGrade { get; set; } = new HashSet<JobAdvertisementGrade>();
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();



    }
}
