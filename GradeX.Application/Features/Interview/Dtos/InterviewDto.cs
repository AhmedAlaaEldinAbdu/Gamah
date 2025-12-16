
using GradeX.Domain.Enums;

public class InterviewDto
{
    public Guid Id { get; set; }
    public Guid SchoolBranchesId { get; set; }
    public Guid JobAdvertisementId { get; set; }

    public string JobAdvertisementName {  get; set; }
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; }

    // ?????? (Teacher ???)
    public Guid? SupervisorId { get; set; }
    public string? SupervisorName { get; set; }

    // ???????
    public DateTime InterviewDate { get; set; }

    // ?????
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public InterViewType? InterViewType { get; set; }
    public string? MeetingLink { get; set; }


}


