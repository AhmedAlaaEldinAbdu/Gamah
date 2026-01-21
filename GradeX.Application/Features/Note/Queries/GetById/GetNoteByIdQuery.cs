
namespace GradeX.Application.Features.Notes.Queries.GetById
{
    public class GetNoteByIdQuery : IRequest<ResponseResult<NoteDto>>
    {
        public Guid Id { get; set; }
    }
}