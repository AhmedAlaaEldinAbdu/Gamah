using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.RequestForgetPassword
{
    public class RequestForgetPasswordLandingCommand : IRequest<ResponseResult<bool>>
    {
        public RequestForgetPasswordDto DTO { get; set; }
    }
}
