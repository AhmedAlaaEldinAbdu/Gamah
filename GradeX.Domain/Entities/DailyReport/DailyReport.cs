using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.DailyReport
{
    public class DailyReport : BaseAuditableEntity
    {
        public virtual Teacher Teacher { get; set; }
        public Guid TeacherId { get; set; }

        public virtual Classroom Classroom { get; set; }
        public Guid ClassroomId { get; set; }

        public virtual Grade Grade { get; set; }
        public Guid GradeId { get; set; }

        public ICollection<DailyReportStudent> DailyReportStudents { get; set; } = new List<DailyReportStudent>();
    }
}
