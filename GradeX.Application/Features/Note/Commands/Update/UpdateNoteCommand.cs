
namespace GradeX.Application.Features.Notes.Commands.Update
{
    public class UpdateNoteCommand : CreateNoteDto, IRequest<ResponseResult<NoteDto>>
    {
        public Guid Id { get; set; }


    }
}