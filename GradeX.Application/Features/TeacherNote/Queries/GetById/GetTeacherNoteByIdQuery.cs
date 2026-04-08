
namespace GradeX.Application.Features.TeacherNotes.Queries.GetById
{
    public class GetTeacherNoteByIdQuery : IRequest<TeacherResponseResult<TeacherNoteDto>>
    {
        public Guid Id { get; set; }
    }
}