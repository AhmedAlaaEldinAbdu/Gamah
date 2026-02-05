

namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetAllStudentAttendanceRequest
    {
        public Guid StudentId { get; set; }
        public AttendanceStatus? Status { get; set; }
        public DateTime? Date { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
