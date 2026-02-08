

namespace GradeX.Application.Features.TeacherNotes.Commands.Delete
{
    public class DeleteTeacherNoteCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}