using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.StudentHomework.Query.GetById
{
    public class GetStudentHomeworkByIdQuery : IRequest<ResponseResult<StudentHomeworkDto>>
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";
    }
}
