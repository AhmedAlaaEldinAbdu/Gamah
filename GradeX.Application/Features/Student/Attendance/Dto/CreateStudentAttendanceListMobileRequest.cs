
namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class CreateStudentAttendanceListMobileRequest
    {
        public List<Guid> StudentIds { get; set; }

        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; }

        // ⭐ وقت التأخير
        public TimeSpan? DelayTime { get; set; }
    }
}
