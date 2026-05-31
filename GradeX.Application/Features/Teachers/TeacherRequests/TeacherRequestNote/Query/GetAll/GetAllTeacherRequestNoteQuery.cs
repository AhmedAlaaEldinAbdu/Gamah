using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetAll
{
    public class GetAllTeacherRequestNoteQuery : IRequest<ResponseResult<GetAllTeacherRequestNoteDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTeacherName { get; set; }
        public DateTime? Date { get; set; }
    }
}
