
using GradeX.Domain.Enums;

public class LeaveDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string LeaveCategory { get; set; }
    public string? Reason { get; set; }
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public string CountryNameAR { get; set; }
    public string CountryNameEN { get; set; }
}


