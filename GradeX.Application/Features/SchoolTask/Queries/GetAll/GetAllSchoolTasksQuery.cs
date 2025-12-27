
namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllSchoolTasksQuery : IRequest<ResponseResult<GetAllSchoolTaskDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";



    }
}