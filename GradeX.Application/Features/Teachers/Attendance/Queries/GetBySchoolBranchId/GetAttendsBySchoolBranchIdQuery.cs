

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetBySchoolBranchId
{
    public class GetAttendsBySchoolBranchIdQuery : IRequest<ResponseResult<GetAttendsBySchoolBranchIdDto>>
    {
        public GetAttendsBySchoolBranchIdRequest Request { get; set; }

        public GetAttendsBySchoolBranchIdQuery(GetAttendsBySchoolBranchIdRequest request)
        {
            Request = request;
        }
    }
}
