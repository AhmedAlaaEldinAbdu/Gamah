namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto
{
    public class GetAllTeacherRequestNoteDto : PaginationResultDto
    {
        public List<TeacherRequestNoteDto> Notes { get; set; } = new List<TeacherRequestNoteDto>();
    }
}
