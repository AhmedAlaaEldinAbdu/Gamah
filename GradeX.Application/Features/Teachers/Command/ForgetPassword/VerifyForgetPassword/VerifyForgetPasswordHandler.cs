using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using Microsoft.Extensions.Localization;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordHandler(
   IPasswordService _passwordService, IStringLocalizer<SharedResource> _localizer) :
    IRequestHandler<VerifyForgetPasswordCommand, TeacherResponseResult<VerifyForgetPasswordResponseDto>>
    {
        public async Task<TeacherResponseResult<VerifyForgetPasswordResponseDto>> Handle(
            VerifyForgetPasswordCommand request,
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

            return TeacherResponseResult<VerifyForgetPasswordResponseDto>.Success(
                result.Value,
                _localizer["OTP_VERIFIED_SUCCESSFULLY"]
            );
        }
    }
}
