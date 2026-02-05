

namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetAllStudentAttendanceDto : PaginationResultDto
    {
        public List<StudentAttendanceDto> Attendances { get; set; } = new List<StudentAttendanceDto>();

        public int TotalAttendance {  get; set; }
        public int TotalAbsence { get; set; }
        public int TotalLate { get; set; }
    }
}
