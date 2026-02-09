
namespace GradeX.Application.Features.TeacherNotes.Queries.GetAll
{
    public class GetAllTeacherNotesQuery : IRequest<TeacherResponseResult<GetAllTeacherNoteDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}