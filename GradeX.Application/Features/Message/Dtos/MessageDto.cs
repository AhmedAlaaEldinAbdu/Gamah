
using Microsoft.AspNetCore.Http;

public class MessageDto
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchesId { get; set; }
    public Guid? StudentId { get; set; }
    public string StudentName { get; set; }
    public string StudentPicture { get; set; }
    public virtual List<MessageTeacherDto> Teachers { get; set; } = new List<MessageTeacherDto>();
    public virtual List<MessageAttachmentDto> Atachments { get; set; } = new List<MessageAttachmentDto>();
    public string message { get; set; }

}
public class MessageAttachmentDto
{
    public Guid Id { get; set; }
    public string FileUrl { get; set; }
    public string FileName { get; set; }
}
public class MessageTeacherDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}


