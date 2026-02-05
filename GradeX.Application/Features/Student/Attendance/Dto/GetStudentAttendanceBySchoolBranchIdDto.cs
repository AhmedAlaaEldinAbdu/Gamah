
namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetStudentAttendanceBySchoolBranchIdDto : PaginationResultDto
    {
        public List<StudentAttendsBySchoolBranchIdDto> StudentsAttends { get; set; } = new List<StudentAttendsBySchoolBranchIdDto>();
    }
}
