
public class MonthlyCalendarDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public DateTime Day { get; set; }
    public MonthlyCalendarDuration Duration { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public Guid SchoolBranchesId { get; set; }
    public List<GradeCalendarDto> Grade { get; set; } = new List<GradeCalendarDto>();
    public List<ClassCalendarDto> Class { get; set; } = new List<ClassCalendarDto>();


}
public class GradeCalendarDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
}
public class ClassCalendarDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
}


