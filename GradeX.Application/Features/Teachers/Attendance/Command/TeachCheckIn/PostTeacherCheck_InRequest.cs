

namespace GradeX.Application.Features.Teachers.Attendance.Command.TeachCheckIn
{
    public class PostTeacherCheck_InRequest
    {
        public Guid TeacherId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan CheckInTime { get; set; }
    }
}
