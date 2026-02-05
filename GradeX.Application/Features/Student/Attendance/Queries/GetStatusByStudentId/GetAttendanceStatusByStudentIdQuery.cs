

namespace GradeX.Application.Features.Student.Attendance.Queries.GetStatusByStudentId
{
    public class GetAttendanceStatusByStudentIdQuery : IRequest<ResponseResult<GetAttendanceStatusByStudentIdResponse>>
    {
       public GetAttendanceStatusByStudentIdRequest dto {  get; set; }

        public GetAttendanceStatusByStudentIdQuery(GetAttendanceStatusByStudentIdRequest dto)
        {
            this.dto = dto;
        }
    }
}
