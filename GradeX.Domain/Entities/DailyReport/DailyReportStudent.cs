using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.DailyReports
{
    public class DailyReportStudent : BaseAuditableEntity
    {
        public Guid DailyReportId { get; set; }
        public virtual DailyReport DailyReport { get; set; }

        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

  
    }
}
