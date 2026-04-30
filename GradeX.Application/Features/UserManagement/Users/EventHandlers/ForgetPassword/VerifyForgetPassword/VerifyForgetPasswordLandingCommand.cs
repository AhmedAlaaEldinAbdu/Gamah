using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordLandingCommand : IRequest<ResponseResult<VerifyForgetPasswordResponseDto>>
    {
        public VerifyForgetPasswordDto DTO { get; set; }
    }
}
