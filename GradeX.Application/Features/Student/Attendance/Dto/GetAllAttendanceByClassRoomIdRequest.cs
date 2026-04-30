

namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetAllAttendanceByClassRoomIdRequest
    {
         public string? Search {  get; set; }
         public int PageIndex { get; set; }
         public int PageSize { get; set; }
        public DateTime? Date {  get; set; }

    }
}
