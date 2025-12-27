
namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllSchoolTasksQuery : IRequest<ResponseResult<GetAllSchoolTaskDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";


        public string? Name { get; set; }
        public Guid? AcademicYearId { get; set; }
        public Guid? MaterialId { get; set; }
        public TaskType? TaskType { get; set; }
        public Guid? SchoolBranchesId { get; set; }



    }
}