
namespace GradeX.Application.Features.Notes.Queries.GetAll
{
    public class GetAllNotesQuery : IRequest<ResponseResult<GetAllNoteDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}