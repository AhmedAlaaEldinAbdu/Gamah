
namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdQuery : IRequest<ResponseResult<TaskCorrectionDto>>
    {
        public Guid TaskStudentId { get; set; }
    }
}