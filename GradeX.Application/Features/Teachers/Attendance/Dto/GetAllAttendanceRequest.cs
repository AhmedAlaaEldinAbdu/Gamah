

namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class GetAllAttendanceRequest
    {
        public Guid TeacherId { get; set; }
        public AttendanceStatus? Status { get; set; }
        public DateTime? Date { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
