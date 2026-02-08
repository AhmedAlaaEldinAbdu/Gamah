
using GradeX.Infrastructure.Migrations;

public class TeacherMessageDto
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchesId { get; set; }
    public string SchoolName { get; set; }
    public Guid? TeacherId { get; set; }
    public  List<MessageAtachmentsDto> MessageAtachments { get; set; } = new List<MessageAtachmentsDto>();
    public  List<MessageStudentsDto> MessageStudents { get; set; } = new List<MessageStudentsDto>();
    public Guid? GradeId { get; set; }
    public string? GradeName { get; set; }

    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }

    public string message { get; set; }
    public SendType? SendType { get; set; }

}
public class MessageStudentsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
public class MessageAtachmentsDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }

}


