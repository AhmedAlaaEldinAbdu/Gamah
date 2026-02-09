

namespace GradeX.Application.Features.Teachers.Attendance.Command.TeacherCheckOut
{
    public class PostTeacherCheck_OutRequest
    {
        public Guid TeacherId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan CheckOutTime { get; set; }
    }
}
