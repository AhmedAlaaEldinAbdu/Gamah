
namespace GradeX.Application.Features.TeacherMessages.Queries.GetById
{
    public class GetTeacherMessageByIdQuery : IRequest<TeacherResponseResult<TeacherMessageDto>>
    {
        public Guid Id { get; set; }
    }
}