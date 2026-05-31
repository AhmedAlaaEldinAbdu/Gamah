namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto
{
    public class TeacherRequestNoteDto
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
        public List<TeacherRequestNoteReceiverDto> Receivers { get; set; } = new List<TeacherRequestNoteReceiverDto>();
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public NoteType NoteType { get; set; }
        public SendType? SendType { get; set; }
    }
    public class TeacherRequestNoteReceiverDto
    {
        public Guid ReceiverId { get; set; }
        public string ReceiverName { get; set; }
    }
}
