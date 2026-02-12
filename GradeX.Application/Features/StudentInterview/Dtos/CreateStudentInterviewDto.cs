
public class CreateStudentInterviewDto
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public Guid SchoolBranchesId { get; set; }

    // المعلم
    public Guid StudentId { get; set; }
    // المشرف (Teacher آخر)
    public Guid? SupervisorId { get; set; }
    // التاريخ
    public DateTime InterviewDate { get; set; }
    // الوقت
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}


