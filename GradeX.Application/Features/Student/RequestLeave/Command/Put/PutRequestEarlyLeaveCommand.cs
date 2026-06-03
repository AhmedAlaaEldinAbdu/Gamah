using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutStudentRequestEarlyLeaveCommand : IRequest<ResponseResult<StudentRequestEarlyLeaveDto>>
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid SchoolBranchId { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string? Reason { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
