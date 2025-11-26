
namespace GradeX.Application.Features.Interviews.Queries.GetAll
{
    public class GetAllInterviewsQuery : IRequest<ResponseResult<GetAllInterviewDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}