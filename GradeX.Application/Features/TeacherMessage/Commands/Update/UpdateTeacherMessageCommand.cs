
namespace GradeX.Application.Features.TeacherMessages.Commands.Update
{
    public class UpdateTeacherMessageCommand : CreateTeacherMessageDto, IRequest<TeacherResponseResult<TeacherMessageDto>>
    {
        public Guid Id { get; set; }



    }
}