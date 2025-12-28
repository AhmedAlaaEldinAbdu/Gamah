
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdQuery : IRequest<ResponseResult<SchoolTaskDto>>
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";

    }
}