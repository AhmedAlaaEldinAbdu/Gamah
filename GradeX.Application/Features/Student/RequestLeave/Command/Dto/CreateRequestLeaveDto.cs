namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Dto
{
    public class CreateStudentRequestLeaveDto
    {
        public Guid StudentId { get; set; }
        public Guid SchoolBranchId { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string? Reason { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
