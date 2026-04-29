
namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllSchoolTasksTeacherQuery : IRequest<TeacherResponseResult<GetAllSchoolTaskDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


        public string? Name { get; set; }
        public Guid? ClassroomId { get; set; }
        public Guid? MaterialId { get; set; }
        public TaskType? TaskType { get; set; }
        public Guid SchoolBranchesId { get; set; }



    }
}