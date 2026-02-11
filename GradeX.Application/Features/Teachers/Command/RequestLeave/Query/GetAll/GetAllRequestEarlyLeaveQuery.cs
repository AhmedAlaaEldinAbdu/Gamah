using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetAll
{
    public class GetAllRequestEarlyLeaveQuery : IRequest<TeacherResponseResult<GetAllRequestEarlyLeaveDto>>
    {
            public int PageNumber { get; set; } = 1;
            public int PageSize { get; set; } = 10;
    }
}
