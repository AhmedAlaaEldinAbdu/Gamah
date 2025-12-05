

namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class GetAllAttendanceDto : PaginationResultDto
    {
        public List<AttendanceDto> Attendances { get; set; } = new List<AttendanceDto>();

        public int TotalAttendance {  get; set; }
        public int TotalAbsence { get; set; }
        public int TotalLate { get; set; }
    }
}
