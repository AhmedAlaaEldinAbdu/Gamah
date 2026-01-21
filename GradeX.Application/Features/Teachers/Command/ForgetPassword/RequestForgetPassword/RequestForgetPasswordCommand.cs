using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.RequestForgetPassword
{
    public class RequestForgetPasswordCommand : IRequest<TeacherResponseResult<bool>>
    {
        public RequestForgetPasswordDto DTO { get; set; }
    }
}
