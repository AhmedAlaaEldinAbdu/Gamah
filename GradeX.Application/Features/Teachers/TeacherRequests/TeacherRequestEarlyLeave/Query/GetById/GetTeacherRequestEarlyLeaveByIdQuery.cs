using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetById
{
    public class GetTeacherRequestEarlyLeaveByIdQuery : IRequest<ResponseResult<TeacherRequestEarlyLeaveDto>>
    {
        public Guid Id { get; set; }
    }
}
