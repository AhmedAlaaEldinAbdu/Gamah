
using Microsoft.AspNetCore.Http;

public class CreateLKQualificationDto
{
    public string NameAr {  get; set; }
    public string NameEn {  get; set; }
    public string? College {  get; set; }
    public string? Specialty {  get; set; }
    public IFormFile? certificateUrl {  get; set; }
    public DateTime? GraduationYear { get; set; }
}


