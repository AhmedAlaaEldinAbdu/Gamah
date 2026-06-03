using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetById
{
    public class GetByTeacherRequestMessageIdQuery : IRequest<ResponseResult<TeacherRequestMessageDto>>
    {
        public Guid Id { get; set; }
    }
}
