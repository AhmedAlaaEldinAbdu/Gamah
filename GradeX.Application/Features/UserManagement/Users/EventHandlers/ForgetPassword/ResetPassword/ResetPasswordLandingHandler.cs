using GradeX.Application.Common.Response.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.ResetPassword
{
    public class ResetPasswordLandingHandler(
        IPasswordService passwordService, UserManager<ApplicationUser> _userManager,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ResetPasswordLandingCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(ResetPasswordLandingCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == request.dTO.UserId);
            if (user == null)
                throw new NotFoundException("USER_NOT_FOUND");

            var hasPassword = await _userManager.HasPasswordAsync(user);

            IdentityResult result;

            if (hasPassword)
            {
                // في حالة وجود باسورد حالي، استخدم ChangePasswordAsync
                // بس بما إننا معندناش الباسورد القديم، نقدر نستخدم ResetPasswordToken
                result = await _userManager.ResetPasswordAsync(user, request.dTO.ResetToken, request.dTO.Password);
            }
            else
            {
                // لو المستخدم ملوش باسورد أساسًا
                result = await _userManager.AddPasswordAsync(user, request.dTO.Password);

            }

            if (!result.Succeeded)
            {

                var errorDetails = result.Errors.Select(e => new details
                {
                    parameter = "RestPassword",
                    message = _localizer[e.Description]
                }).ToList();

                throw new UnauthenticatedException(
                    "RESET_PASSWORD_FAILED",
                    _localizer,
                    errorDetails
                );

            }
            return ResponseResult<bool>.Success(true, _localizer["RESET_PASSWORD_SUCCESSFULY"]);
        }
    }
}