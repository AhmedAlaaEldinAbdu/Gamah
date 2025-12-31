
namespace GradeX.Application.Features.TaskStudents.Queries.GetById
{
    public class GetTaskStudentByIdQuery : IRequest<ResponseResult<TaskStudentDto>>
    {
        public Guid Id { get; set; }
    }
}