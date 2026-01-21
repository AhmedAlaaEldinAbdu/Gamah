public class CreateInterviewDto
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public Guid SchoolBranchesId { get; set; }
    public Guid JobAdvertisementId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid? SupervisorId { get; set; }
    public DateTime InterviewDate { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public InterViewType? InterViewType { get; set; }
}


