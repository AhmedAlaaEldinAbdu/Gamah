namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto
{
    public class GetAllTeacherRequestMessageDto : PaginationResultDto
    {
        public List<TeacherRequestMessageDto> TeacherRequestMessages { get; set; } = new List<TeacherRequestMessageDto>();
    }
}
