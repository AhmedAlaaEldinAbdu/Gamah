using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetAll
{
    public class GetAllTeacherRequestEarlyLeaveQuery : IRequest<ResponseResult<GetAllTeacherRequestEarlyLeaveDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
