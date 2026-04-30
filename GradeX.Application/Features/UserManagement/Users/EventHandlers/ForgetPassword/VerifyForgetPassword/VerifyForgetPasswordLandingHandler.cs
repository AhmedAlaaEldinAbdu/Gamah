using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using Microsoft.Extensions.Localization;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordLandingHandler(
   IPasswordService _passwordService, IStringLocalizer<SharedResource> _localizer) :
    IRequestHandler<VerifyForgetPasswordLandingCommand, ResponseResult<VerifyForgetPasswordResponseDto>>
    {
        public async Task<ResponseResult<VerifyForgetPasswordResponseDto>> Handle(
            VerifyForgetPasswordLandingCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _passwordService.VerifyForgetPassword(new VerifyForgetPasswordDto
            {
                Email = request.DTO.Email,
                PhoneNumber = request.DTO.PhoneNumber,
                CountryCode = request.DTO.CountryCode,
                Otp = request.DTO.Otp
            });

            if (!result.IsSuccess)
            {
                throw new UnauthenticatedException(
                    "UNAUTHENTICATED",
                    _localizer,
                    new List<details>
                    {
                    new details
                    {
                        parameter = "VerifyForgetPassword",
                        message = _localizer["INVALID_OTP"]
                    }
                    });
            }

            return ResponseResult<VerifyForgetPasswordResponseDto>.Success(
                result.Value,
                _localizer["OTP_VERIFIED_SUCCESSFULLY"]
            );
        }
    }
}
