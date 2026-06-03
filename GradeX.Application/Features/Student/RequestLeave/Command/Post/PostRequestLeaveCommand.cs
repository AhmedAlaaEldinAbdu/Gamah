using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostStudentRequestLeaveCommand : IRequest<ResponseResult<StudentRequestEarlyLeaveDto>>
    {
        public PostStudentRequestLeaveCommand(CreateStudentRequestLeaveDto dto)
        {
            Dto = dto;
        }

        public CreateStudentRequestLeaveDto Dto { get; set; }
    }
}
