
namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class GetAttendsBySchoolBranchIdDto : PaginationResultDto
    {
        public List<TeacherAttendsBySchoolBranchIdDto> TeachersAttends { get; set; } = new List<TeacherAttendsBySchoolBranchIdDto>();
    }
}
