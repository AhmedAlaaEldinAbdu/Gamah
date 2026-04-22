
namespace GradeX.Application.Features.StudentInterviews.Queries.GetAll
{
    public class GetAllStudentInterviewsQuery : IRequest<ResponseResult<GetAllStudentInterviewDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? StudentName { get; set; }
        public Guid? GradeId { get; set; }
        public DateTime? Date {  get; set; }
        public Guid schoolBranchId { get; set; }



    }
}