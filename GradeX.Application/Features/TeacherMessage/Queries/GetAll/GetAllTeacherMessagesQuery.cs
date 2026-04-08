
namespace GradeX.Application.Features.TeacherMessages.Queries.GetAll
{
    public class GetAllTeacherMessagesQuery : IRequest<TeacherResponseResult<GetAllTeacherMessageDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}