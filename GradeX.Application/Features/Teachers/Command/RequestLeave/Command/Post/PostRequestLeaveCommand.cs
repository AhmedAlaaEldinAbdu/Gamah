using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveCommand : IRequest<TeacherResponseResult<RequestEarlyLeaveDto>>
    {
        public PostRequestLeaveCommand(CreateRequestLeaveDto dto)
        {
            Dto = dto;
        }

        public CreateRequestLeaveDto Dto { get; set; }
    }
}
