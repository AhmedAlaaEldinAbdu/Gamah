
namespace GradeX.Application.Features.Student.Attendance.Queries.GetStatusByStudentId
{
    public class GetAttendanceStatusByStudentIdRequest
    {
        public Guid StudentId { get; set; }
        public DateTime? Date { get; set; }
    }
}
