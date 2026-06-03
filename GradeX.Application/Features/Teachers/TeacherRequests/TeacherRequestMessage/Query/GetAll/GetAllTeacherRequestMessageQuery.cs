using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetAll
{
    public class GetAllTeacherRequestMessageQuery : IRequest<ResponseResult<GetAllTeacherRequestMessageDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTeacherName { get; set; }
        public DateTime? Date { get; set; }
    }
}
