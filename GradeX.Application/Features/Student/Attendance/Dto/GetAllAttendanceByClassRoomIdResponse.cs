

namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetAllAttendanceByClassRoomIdResponse : PaginationResultDto
    {
        public int TotalStudents { get; set; }
        public int TotalAttendance { get; set; }
        public int TotalAbsence { get; set; }
        public int TotalDelay { get; set; }
        public List<GetAllAttendanceByClassRoomIdDto> Attendances { get; set; } = new();
    }
}
