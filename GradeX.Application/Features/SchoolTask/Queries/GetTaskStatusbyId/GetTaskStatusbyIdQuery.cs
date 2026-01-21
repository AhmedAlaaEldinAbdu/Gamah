
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdQuery : IRequest<ResponseResult<GetTaskStatusbyIdDto>>
    {
        public Guid Id { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";
        public string? StudentName { get; set; }
        public SubmissionStatus? SubmissionStatus { get; set; }
    }
}