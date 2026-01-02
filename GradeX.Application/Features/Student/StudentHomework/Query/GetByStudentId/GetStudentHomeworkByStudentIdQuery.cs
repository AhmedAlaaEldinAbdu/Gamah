

namespace GradeX.Application.Features.Student.StudentHomework.Query.GetByStudentId
{
    public class GetStudentHomeworkByStudentIdQuery : IRequest<ResponseResult<GetStudentHomeworkByStudentIdResponse>>
    {
        public required Guid StudentId { get; set; }
        public string Language { get; set; } = "ar";
      
    }
}
