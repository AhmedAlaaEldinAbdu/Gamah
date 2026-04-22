
namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class GetAttendsBySchoolBranchIdDto : PaginationResultDto
    {
        public int TotalAttendance { get; set; }
        public int TotalAbsence { get; set; }
        public int TotalDelay { get; set; }
        public decimal AttendancePercentage { get; set; }

        public List<TeacherAttendsBySchoolBranchIdDto> TeachersAttends { get; set; } = new List<TeacherAttendsBySchoolBranchIdDto>();
    }
}
