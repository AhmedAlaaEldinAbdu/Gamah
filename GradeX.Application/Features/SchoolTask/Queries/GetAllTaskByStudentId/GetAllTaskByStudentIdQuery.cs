
namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllTaskByStudentIdQuery : IRequest<ResponseResult<GetAllTaskByStudentIdDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";

        public Guid StudentId { get; set; }
        public DateTime? Date {  get; set; }
        public SubmissionStatus? SubmissionStatus { get; set; }
        public Guid? MaterialId { get; set; }
        public TaskType? TaskType { get; set; }



    }
}