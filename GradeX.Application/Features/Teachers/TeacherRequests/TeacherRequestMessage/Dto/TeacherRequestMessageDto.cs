namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto
{
    public class TeacherRequestMessageDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string SchoolBranchNameAr { get; set; }
        public string SchoolBranchNameEn { get; set; }
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeNameAr { get; set; }
        public string? GradeNameEn { get; set; }
        public Guid? ClassroomId { get; set; }
        public string? ClassroomNameAr { get; set; }
        public string? ClassroomNameEn { get; set; }
        public List<TeacherRequestMessageReceiverDto> Receivers { get; set; } = new List<TeacherRequestMessageReceiverDto>();
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public SendType? SendType { get; set; }
    }
    public class TeacherRequestMessageReceiverDto
    {
        public Guid ReceiverId { get; set; }
        public string ReceiverName { get; set; }
    }
}
