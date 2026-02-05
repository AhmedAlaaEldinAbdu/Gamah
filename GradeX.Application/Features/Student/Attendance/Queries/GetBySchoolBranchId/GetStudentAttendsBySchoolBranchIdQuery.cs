

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetBySchoolBranchId
{
    public class GetStudentAttendsBySchoolBranchIdQuery : IRequest<ResponseResult<GetStudentAttendanceBySchoolBranchIdDto>>
    {
        public GetStudentAttendsByBranchIdRequest Request { get; set; }

        public GetStudentAttendsBySchoolBranchIdQuery(GetStudentAttendsByBranchIdRequest request)
        {
            Request = request;
        }
    }
}
