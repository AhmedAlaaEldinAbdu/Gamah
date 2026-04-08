
namespace GradeX.Application.Features.TeacherNotes.Commands.Update
{
    public class UpdateTeacherNoteCommand : IRequest<TeacherResponseResult<TeacherNoteDto>>
    {
        public Guid Id { get; set; }

        public CreateTeacherNoteDto Dto { get; set; }

    }
}