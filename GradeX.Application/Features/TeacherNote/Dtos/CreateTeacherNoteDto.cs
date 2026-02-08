
using GradeX.Infrastructure.Migrations;
using Microsoft.AspNetCore.Http;

public class CreateTeacherNoteDto
{
 
    public Guid? TeacherId { get; set; }
    public string note { get; set; }
    public NoteType NoteType { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? ClassroomId { get; set; }
    public  List<Guid> StudentIds { get; set; } = new List<Guid>();
    public SendType? SendType { get; set; }
    public List<IFormFile> Attachments { get; set; } = new List<IFormFile>();
}


