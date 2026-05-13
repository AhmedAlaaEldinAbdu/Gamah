namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto
{
    public class TeacherRequestEarlyLeaveDto
    {
        public Guid Id { get; set; }

        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public TimeSpan Duration => ToTime - FromTime;

        public string? Reason { get; set; }
        public RequestStatus RequestStatus { get; set; }

        public List<TeacherRequestLeaveAttachmentDto> Attachments { get; set; } = new List<TeacherRequestLeaveAttachmentDto>();
    }
    public class TeacherRequestLeaveAttachmentDto
    {
        public Guid Id { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
    }
}
