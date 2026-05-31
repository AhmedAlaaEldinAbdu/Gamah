using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetById
{
    public class GetByTeacherRequestNoteIdQuery : IRequest<ResponseResult<TeacherRequestNoteDto>>    
    {
        public Guid Id { get; set; }
    }
}
