
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Http;

public class CreateMessageDto
{
    public Guid? SchoolBranchesId { get; set; }
    public Guid StudentId { get; set; }
    public virtual List<Guid> TeacherIds { get; set; } = new List<Guid>();
    public virtual List<IFormFile> Atachments { get; set; } = new List<IFormFile>();
    public string message { get; set; }

}


