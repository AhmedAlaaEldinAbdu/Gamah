using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById
{
    public class GetRequestEarlyLeaveByIdQuery : IRequest<TeacherResponseResult<RequestEarlyLeaveDto>>
    {
        public Guid Id { get; set; }
    }
}
