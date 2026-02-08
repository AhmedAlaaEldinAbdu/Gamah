
using Microsoft.AspNetCore.Http;

public class CreateTeacherMessageDto
{
    public Guid? SchoolBranchesId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? ClassroomId {  get; set; }
    public SendType? SendType { get; set; }

    public  List<Guid> StudentIds { get; set; } = new List<Guid>();
    public  List<IFormFile> Attachments { get; set; } = new List<IFormFile>();
    public string message { get; set; }
}


