
namespace GradeX.Application.Features.StudentInterviews.Queries.GetById
{
    public class GetStudentInterviewByIdQuery : IRequest<ResponseResult<StudentInterviewDto>>
    {
        public Guid Id { get; set; }
    }
}