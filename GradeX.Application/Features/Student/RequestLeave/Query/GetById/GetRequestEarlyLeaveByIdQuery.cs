using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById
{
    public class GetStudentRequestEarlyLeaveByIdQuery : IRequest<ResponseResult<StudentRequestEarlyLeaveDto>>
    {
        public Guid Id { get; set; }
    }
}
