using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.ResetPassword
{
    public class ResetPasswordLandingCommand : IRequest<ResponseResult<bool>>
    {
        public ResetPasswordTeacherDto dTO { get; set; }
    }
}
