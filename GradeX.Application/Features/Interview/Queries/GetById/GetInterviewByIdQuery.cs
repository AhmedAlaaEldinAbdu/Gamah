
namespace GradeX.Application.Features.Interviews.Queries.GetById
{
    public class GetInterviewByIdQuery : IRequest<ResponseResult<InterviewDto>>
    {
        public Guid Id { get; set; }
    }
}