
using Microsoft.AspNetCore.Http;

public class TeacherNoteDto
{
    public Guid Id { get; set; }
    public Guid? TeacherId { get; set; }
    public string? TeacherName { get; set; }

    public string note { get; set; }
    public NoteType NoteType { get; set; }
    public Guid? GradeId { get; set; }
    public string? GradeName { get; set; }

    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }

    public List<NoteStudentsDto> StudentIds { get; set; } = new List<NoteStudentsDto>();
    public SendType? SendType { get; set; }
    public List<NoteAtachmentsDto> Attachments { get; set; } = new List<NoteAtachmentsDto>();

}

public class NoteStudentsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
public class NoteAtachmentsDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }

}

