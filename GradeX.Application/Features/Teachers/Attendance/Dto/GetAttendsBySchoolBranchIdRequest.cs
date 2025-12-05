
namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class GetAttendsBySchoolBranchIdRequest
    {
        public Guid SchoolBrancheId { get; set; }
        public AttendanceStatus? Status { get; set; }
        public string? Search {  get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public Guid? ClassroomId { get; set; }
        public TeacherGender? Gender { get; set; }
        public DateTime? Date { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // الصفوف الدراسيه
    }
}
