using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Students
{
    public class StudentInterview : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
 
        // المعلم
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        // المشرف (Teacher آخر)
        public Guid? SupervisorId { get; set; }
        public virtual Teacher? Supervisor { get; set; }
        // التاريخ
        public DateTime InterviewDate { get; set; }
        // الوقت
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public bool? IsConfirmed { get; set; } = false;

    }
}
