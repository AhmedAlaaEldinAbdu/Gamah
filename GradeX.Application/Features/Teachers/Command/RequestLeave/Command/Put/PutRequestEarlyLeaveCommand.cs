using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutRequestEarlyLeaveCommand : IRequest<TeacherResponseResult<bool>>
    {
        public Guid Id { get; set; }
        public Guid TeacherId { get; set; }

        public Guid AttendanceId { get; set; }
        public Guid SchoolBranchId { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string? Reason { get; set; }
        public IFormFile? Attachment { get; set; }
        public string? AttachmentFile { get; set; }
    }
}
