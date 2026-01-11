using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordCommand : IRequest<TeacherResponseResult<VerifyForgetPasswordResponseDto>>
    {
        public VerifyForgetPasswordDto DTO { get; set; }
    }
}
