
using GradeX.Domain.Entities.School;
using GradeX.Domain.Enums;

public class CreateInterviewDto
{
    public Guid SchoolBranchesId { get; set; }
    // الإعلان
    public Guid JobAdvertisementId { get; set; }

    // المعلم
    public Guid TeacherId { get; set; }

    // المشرف (Teacher آخر)
    public Guid? SupervisorId { get; set; }

    // التاريخ
    public DateTime InterviewDate { get; set; }

    // الوقت
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public InterViewType? InterViewType { get; set; }
    public string? MeetingLink { get; set; }

}


