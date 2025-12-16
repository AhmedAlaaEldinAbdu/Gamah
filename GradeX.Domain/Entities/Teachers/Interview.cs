namespace GradeX.Domain.Entities.Teachers
{
    public class Interview : BaseAuditableEntity
    {
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
        // الإعلان
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }

        // المعلم
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        // المشرف (Teacher آخر)
        public Guid? SupervisorId { get; set; }
        public virtual Teacher? Supervisor { get; set; }

        // التاريخ
        public DateTime InterviewDate { get; set; }

        // الوقت
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public InterViewType? InterViewType { get; set; }

        public string? MeetingLink { get; set; }

        


    }
}
