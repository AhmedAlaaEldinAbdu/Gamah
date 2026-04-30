
namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdTeacherQuery : IRequest<TeacherResponseResult<TaskCorrectionDto>>
    {
        public Guid TaskStudentId { get; set; }
    }
}