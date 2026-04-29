

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetAllByClassRoomId
{
    public class GetAllAttendanceByClassRoomIdQuery : IRequest<TeacherResponseResult<GetAllAttendanceByClassRoomIdResponse>>
    {
        public GetAllAttendanceByClassRoomIdQuery(Guid classRoomId, Guid schoolBrancheId , GetAllAttendanceByClassRoomIdRequest dto)
        {
            ClassRoomId = classRoomId;
            this.dto = dto;
            SchoolBrancheId = schoolBrancheId;
        }

        public Guid ClassRoomId { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public GetAllAttendanceByClassRoomIdRequest dto { get; set; }
    }
}
