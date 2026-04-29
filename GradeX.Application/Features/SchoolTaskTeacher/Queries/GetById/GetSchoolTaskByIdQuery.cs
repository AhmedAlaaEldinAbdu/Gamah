
namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdTeacherQuery : IRequest<TeacherResponseResult<SchoolTaskDto>>
    {
        public Guid Id { get; set; }

    }
}