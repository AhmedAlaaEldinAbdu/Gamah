using GradeX.Domain.Entities.Books;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Students.StudentHomework;
using GradeX.Domain.Entities.Tasks;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Education
{
    public class Material : BaseAuditableEntity
    {
        public string Name { get; set; }
        public string? NameEn{ get; set; }
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public MaterialLevel MaterialLevel { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<MaterialGrade> MaterialGrades { get; set; } = new HashSet<MaterialGrade>();
        public virtual ICollection<BookGrade> BookGrades { get; set; } = new HashSet<BookGrade>();
        public virtual ICollection<JobAdvertismentMaterial> JobAdvertismentMaterials { get; set; } = new HashSet<JobAdvertismentMaterial>();
        public virtual ICollection<TeacherMaterial> TeacherMaterials { get; set; } = new HashSet<TeacherMaterial>();
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>();
        public virtual ICollection<Preparation> Preparations { get; set; } = new HashSet<Preparation>(); // التحضير
        public virtual ICollection<SchoolTask> SchoolTasks { get; set; } = new HashSet<SchoolTask>();
        public virtual ICollection<StudentHomework> StudentHomeworks { get; set; } = new HashSet<StudentHomework>(); // واجب الطالب

    }
}
