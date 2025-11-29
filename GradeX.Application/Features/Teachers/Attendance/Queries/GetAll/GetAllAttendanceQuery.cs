
using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetAll
{
    public class GetAllAttendanceQuery : IRequest<ResponseResult<GetAllAttendanceDto>>
    {
        public GetAllAttendanceRequest Request { get; set; }

        public GetAllAttendanceQuery(GetAllAttendanceRequest request)
        {
            Request = request;
        }
    }
}
