using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetById
{
    public class GetTeacherRequestEarlyLeaveByIdQuery : IRequest<ResponseResult<TeacherRequestEarlyLeaveDto>>
    {
        public GetTeacherRequestEarlyLeaveByIdQuery(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
