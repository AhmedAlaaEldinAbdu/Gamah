
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

public class CreateClassroomDto
{
    public Guid AcademicSystemId { get; set; }
    public Guid GradeId { get; set; }
    public string Name { get; set; }
    public string? Alias { get; set; }
    public int StudentNumber { get; set; }
    public string? Note { get; set; }
    public IFormFile? Image { get; set; }

}


