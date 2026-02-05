

namespace GradeX.Application.Features.StudentApplication.Commands.UpdateStatus
{
    public class UpdateStatusCommand : IRequest<ResponseResult<StudentApplicationDto>>
    {
        public StudentApplicationStatus Status { get; set; } 
        public Guid Id {  get; set; }
    }
}
