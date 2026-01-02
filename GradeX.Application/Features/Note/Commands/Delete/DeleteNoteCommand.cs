

namespace GradeX.Application.Features.Notes.Commands.Delete
{
    public class DeleteNoteCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}