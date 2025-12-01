
namespace GradeX.Application.Features.Students.Queries.GetById
{
    public class GetStudentByIdQuery : IRequest<ResponseResult<StudentDto>>
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";

    }
}