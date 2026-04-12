
using Microsoft.AspNetCore.Http;

public class NoteDto
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchesId { get; set; }
    public Guid? StudentId { get; set; }
    public string StudentName { get; set; }
    public string StudentPicture { get; set; }
    public string note { get; set; }
    public NoteType NoteType { get; set; }

    public virtual List<MessageAttachmentDto> Attachments { get; set; } = new List<MessageAttachmentDto>();

}


