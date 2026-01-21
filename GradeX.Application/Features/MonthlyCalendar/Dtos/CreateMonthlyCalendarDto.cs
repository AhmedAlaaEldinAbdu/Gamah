
public class CreateMonthlyCalendarDto
{

    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public DateTime Day { get; set; }
    public MonthlyCalendarDuration Duration { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public Guid SchoolBranchesId { get; set; }
    public List<Guid> Grades { get; set; } = new List<Guid>();
    public List<Guid> ClassRomms { get; set; } = new List<Guid>();

}


