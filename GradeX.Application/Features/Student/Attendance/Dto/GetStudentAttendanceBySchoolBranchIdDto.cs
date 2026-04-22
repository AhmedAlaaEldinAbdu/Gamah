
namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetStudentAttendanceBySchoolBranchIdDto : PaginationResultDto
    {
        public int TotalAttendance { get; set; }
        public int TotalAbsence { get; set; }
        public int TotalDelay { get; set; }
        public decimal AttendancePercentage { get; set; }

        public List<StudentAttendsBySchoolBranchIdDto> StudentsAttends { get; set; } = new List<StudentAttendsBySchoolBranchIdDto>();
    }
}
