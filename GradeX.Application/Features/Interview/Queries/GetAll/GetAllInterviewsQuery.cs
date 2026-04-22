
namespace GradeX.Application.Features.Interviews.Queries.GetAll
{
    public class GetAllInterviewsQuery : IRequest<ResponseResult<GetAllInterviewDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? TeacherName { get; set; }
        public string? SupervisorName { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public DateTime? Date { get; set; }
        public Guid SchoolBranchesId { get; set; }


    }
}