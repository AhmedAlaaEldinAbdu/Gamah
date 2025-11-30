
using Microsoft.AspNetCore.Http;

public class LKQualificationDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public string? College { get; set; }
    public string? Specialty { get; set; }
    public string? certificateUrl { get; set; }
    public DateTime? GraduationYear { get; set; }
}


