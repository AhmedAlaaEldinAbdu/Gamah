
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Http;

public class CreateNoteDto
{
    public Guid SchoolBranchesId { get; set; }
    public Guid StudentId { get; set; }
    public string note { get; set; }
    public NoteType NoteType { get; set; }

    public  List<IFormFile> Attachments { get; set; } = new List<IFormFile>();
}


