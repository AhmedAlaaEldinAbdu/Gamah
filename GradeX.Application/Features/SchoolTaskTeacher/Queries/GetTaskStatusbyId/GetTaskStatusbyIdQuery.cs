
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdTeacherQuery : IRequest<TeacherResponseResult<GetTaskStatusbyIdDto>>
    {
        public Guid Id { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? StudentName { get; set; }
        public SubmissionStatus? SubmissionStatus { get; set; }
    }
}