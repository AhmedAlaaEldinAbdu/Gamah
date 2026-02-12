namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto
{
    public class RequestEarlyLeaveDto
    {
        public Guid Id { get; set; }
        public Guid TeacherId { get; set; }

        public Guid AttendanceId { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string schoolName { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string? Reason { get; set; }
        public RequestStatus RequestStatus { get; set; }
        public List<RequestEarlyLeaveAttachmentDto> Attachments { get; set; } = new List<RequestEarlyLeaveAttachmentDto>();
    }
    public class RequestEarlyLeaveAttachmentDto
    {
        public Guid Id { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
    }
}
